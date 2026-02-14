# MBI Format Specification

## Overview

MBI (Modbus Image Binary) is a custom 24-bit RGB image format designed specifically for LED display modules with 8×16 pixel blocks. This format optimizes data layout for hardware LED controllers.

## File Structure

```
MBI File = Header (32 bytes) + Pixel Data (3 × rows × cols bytes)
Total Size = 32 + (3 × ImageRows × ImageCols) bytes
```

## Header Format (32 bytes)

| Byte Range | Description | Value |
|------------|-------------|-------|
| 0-4 | Signature | "SIGNA" (0x53, 0x49, 0x47, 0x4E, 0x41) |
| 5-15 | Padding | 0x20 (Space) × 11 bytes |
| 16-17 | Reserved | 0x00, 0x00 |
| 18-19 | Image Rows | MSB, LSB (big-endian) |
| 20-21 | Image Columns | MSB, LSB (big-endian) |
| 22-31 | Reserved | 0x00 × 10 bytes |

### Example Header (64×128 pixels):

```
Offset  Hex Values                                    ASCII
0x00    53 49 47 4E 41 20 20 20 20 20 20 20 20 20 20  SIGNA...........
0x10    20 00 00 00 40 00 80 00 00 00 00 00 00 00 00  ....@...........
0x20    00 00                                         ..
```

## Pixel Data Organization

### LED Module Structure

Images are divided into 8×16 pixel LED modules:
- Each module = 8 rows × 16 columns = 128 pixels
- Each pixel = 3 bytes (R, G, B)
- Each module = 384 bytes

### Module Count

```
Row Modules = ImageRows / 8
Col Modules = ImageCols / 8
Total Modules = Row Modules × Col Modules
```

### Module Ordering

Modules are written in **column-major order**:
```
For each column module (0 to ColModules-1):
    For each row module (0 to RowModules-1):
        Write module data (384 bytes)
```

Example for 64×128 panel:
- 8 row modules (64/8)
- 8 column modules (128/16)
- Order: Col0Row0, Col0Row1, ..., Col0Row7, Col1Row0, Col1Row1, ..., Col7Row7

## Module Internal Structure (384 bytes)

Each module is split into two halves:

### Lower Half (192 bytes): Rows 5-8 (0-indexed: rows 4-7)
### Upper Half (192 bytes): Rows 1-4 (0-indexed: rows 0-3)

Each half contains:
- 4 column groups (cols 0-3, 4-7, 8-11, 12-15)
- 3 color channels (R, G, B)
- 4 columns per group
- 4 rows per half

### Byte Layout for Each Half (192 bytes)

```
For each column group (0-3):
    For each color channel (R, G, B):
        For each column in group (4 columns):
            For each row (4 rows, in reverse order):
                Write 1 byte (color value)
```

### Lower Half Example (Rows 4-7, 0-indexed)

```
Bytes 0-15:   R channel, cols 0-3,  rows 7,6,5,4
Bytes 16-31:  G channel, cols 0-3,  rows 7,6,5,4
Bytes 32-47:  B channel, cols 0-3,  rows 7,6,5,4
Bytes 48-63:  R channel, cols 4-7,  rows 7,6,5,4
Bytes 64-79:  G channel, cols 4-7,  rows 7,6,5,4
Bytes 80-95:  B channel, cols 4-7,  rows 7,6,5,4
Bytes 96-111: R channel, cols 8-11, rows 7,6,5,4
Bytes 112-127: G channel, cols 8-11, rows 7,6,5,4
Bytes 128-143: B channel, cols 8-11, rows 7,6,5,4
Bytes 144-159: R channel, cols 12-15, rows 7,6,5,4
Bytes 160-175: G channel, cols 12-15, rows 7,6,5,4
Bytes 176-191: B channel, cols 12-15, rows 7,6,5,4
```

### Upper Half Example (Rows 0-3, 0-indexed)

Same structure as lower half, but for rows 3,2,1,0 (in reverse order).

## Detailed Byte Order Example

For module at (rowMod=0, colMod=0) in a panel, lower half:

```
Offset from module start:
0: R[7][0], 1: R[6][0], 2: R[5][0], 3: R[4][0],
4: R[7][1], 5: R[6][1], 6: R[5][1], 7: R[4][1],
8: R[7][2], 9: R[6][2], 10: R[5][2], 11: R[4][2],
12: R[7][3], 13: R[6][3], 14: R[5][3], 15: R[4][3],
16-31: Same pattern for G channel
32-47: Same pattern for B channel
...
```

Where `R[row][col]` is the red value at that pixel position within the module.

## Conversion Algorithm

### BMP to MBI

```python
def BitmapToMbi(bitmap, imageRows, imageCols):
    # Resize bitmap to target size
    bitmap = resize(bitmap, imageCols, imageRows)
    
    # Allocate output
    mbiData = bytearray(32 + 3 * imageRows * imageCols)
    
    # Write header
    write_header(mbiData, imageRows, imageCols)
    
    offset = 32
    rowModules = imageRows // 8
    colModules = imageCols // 16
    
    # Column-major module order
    for colMod in range(colModules):
        for rowMod in range(rowModules):
            offset = write_module(mbiData, offset, bitmap, rowMod, colMod)
    
    return mbiData

def write_module(mbiData, offset, bitmap, rowMod, colMod):
    globalRowStart = rowMod * 8
    globalColStart = colMod * 16
    
    # Lower half (rows 4-7)
    offset = write_half(mbiData, offset, bitmap, 
                       globalRowStart + 4, globalColStart)
    
    # Upper half (rows 0-3)
    offset = write_half(mbiData, offset, bitmap, 
                       globalRowStart, globalColStart)
    
    return offset

def write_half(mbiData, offset, bitmap, globalRowStart, globalColStart):
    # 4 column groups
    for colGroup in range(4):
        # R, G, B channels
        for channel in range(3):
            # 4 columns in group
            for localCol in range(4):
                # 4 rows in reverse order
                for rowOffset in range(3, -1, -1):
                    globalRow = globalRowStart + rowOffset
                    globalCol = globalColStart + colGroup * 4 + localCol
                    
                    pixel = bitmap.get_pixel(globalCol, globalRow)
                    value = pixel.R if channel == 0 else (
                           pixel.G if channel == 1 else pixel.B)
                    
                    mbiData[offset] = value
                    offset += 1
    
    return offset
```

## Size Calculations

For various panel sizes:

| Panel Size | Row Modules | Col Modules | Total Modules | MBI Size (bytes) |
|------------|-------------|-------------|---------------|------------------|
| 8×16 | 1 | 1 | 1 | 416 (32+384) |
| 16×32 | 2 | 2 | 4 | 1,568 |
| 32×64 | 4 | 4 | 16 | 6,176 |
| 64×128 | 8 | 8 | 64 | 24,608 |
| 128×256 | 16 | 16 | 256 | 98,336 |

## File Storage in Flash Memory

MBI files are stored in Modbus file records:
- Each file (sector) = 4096 bytes
- Each record = 2 bytes (16-bit word)
- Records per file = 2048

### File Number Calculation

```
Total bytes = MBI size
File count = ceiling(Total bytes / 4096)

For image N (0-indexed):
    byte_offset = N × MBI_size
    start_file_no = base_file_no + (byte_offset / 4096)
    start_record_no = (byte_offset % 4096) / 2
```

### Example: Multiple 64×128 Images

- Each image: 24,608 bytes = 6.01 files
- Starting at File 16:
  - Image 0: Files 16-22, Record 0
  - Image 1: Files 22-28, Record 8
  - Image 2: Files 28-34, Record 16
  - ...

## Implementation Notes

1. **Panel Constraints**: Image dimensions must be multiples of 8 (rows) and 16 (cols)
2. **Color Depth**: Full 24-bit RGB (8 bits per channel)
3. **Endianness**: Big-endian for header dimensions
4. **File Extension**: `.mbi`
5. **Modbus Transmission**: Converted to 16-bit words (records) for FC21 Write File Record

## Applications

- VMS (Variable Message Sign) LED displays
- LED matrix panels with 8×16 module architecture
- Hardware LED controllers with modular scanning
- Traffic signs and information displays
