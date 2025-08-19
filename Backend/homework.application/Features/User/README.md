# User SubmitForm API Documentation

## Overview
API สำหรับการลงทะเบียนผู้ใช้และสร้าง Buddy relationship ผ่านระบบ Code

## Endpoint
`POST /api/user/submit-form`

## Description
API นี้จะทำหน้าที่:
1. ลงทะเบียนผู้ใช้ใหม่หรืออัปเดตข้อมูลผู้ใช้ที่มีอยู่
2. สร้าง Code 5 ตัวอักษรแบบสุ่มสำหรับผู้ใช้ใหม่
3. สร้าง Buddy relationship ถ้ามีการกรอก Code ของผู้ใช้อื่น

## Request Body

```json
{
  "lineUserId": "string",
  "firstName": "string",
  "lastName": "string",
  "nickname": "string",
  "lineId": "string",
  "code": "string?"
}
```

## Parameters

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| lineUserId | string | Yes | Line User ID ของผู้ใช้ |
| firstName | string | Yes | ชื่อจริง |
| lastName | string | Yes | นามสกุล |
| nickname | string | Yes | ชื่อเล่น |
| lineId | string | Yes | Line ID |
| code | string? | No | Code ของผู้ใช้อื่นที่ต้องการสร้าง Buddy (5 ตัวอักษร) |

## Response

### Success Response (200 OK) - New User
```json
{
  "userId": "guid",
  "firstName": "string",
  "lastName": "string",
  "nickname": "string",
  "lineUserId": "string",
  "lineId": "string",
  "linePictureUrl": "string",
  "role": "Student"
}
```

### Success Response (200 OK) - Buddy Created
```json
{
  "message": "Buddy created successfully",
  "user": {
    "userId": "guid",
    "firstName": "string",
    "lastName": "string",
    "nickname": "string",
    "lineUserId": "string",
    "lineId": "string",
    "linePictureUrl": "string",
    "role": "Student"
  },
  "buddy": {
    "id": "guid",
    "userId1": "guid",
    "userId2": "guid",
    "codeRef": "string"
  }
}
```

### Error Responses

#### 400 Bad Request - Code Already Exists
```json
{
  "message": "Code already exists in buddy system"
}
```

## Code Generation

### Code Format
- **ความยาว**: 5 ตัวอักษร
- **ตัวอักษรที่ใช้**: a-z (ตัวพิมพ์เล็ก) และ 0-9
- **ตัวอย่าง**: `abc12`, `def34`, `xyz89`

### Code Generation Logic
1. **ผู้ใช้ใหม่**: ระบบจะสร้าง Code 5 ตัวอักษรแบบสุ่ม
2. **ตรวจสอบความซ้ำ**: Code ที่สร้างจะไม่ซ้ำกับ Code ที่มีอยู่ในระบบ
3. **การสุ่ม**: ใช้ `RandomNumberGenerator` เพื่อความปลอดภัย

### Buddy Creation Logic
1. **ตรวจสอบ Code**: ถ้าผู้ใช้กรอก Code จะตรวจสอบว่ามีอยู่ในระบบหรือไม่
2. **สร้าง Buddy**: ถ้า Code ถูกต้อง จะสร้าง Buddy relationship
3. **ป้องกันการซ้ำ**: ถ้า Code นั้นถูกใช้ไปแล้วจะแจ้ง error

## Example Usage

### Register New User (No Buddy)
```json
{
  "lineUserId": "U1234567890abcdef",
  "firstName": "สมชาย",
  "lastName": "ใจดี",
  "nickname": "ชาย",
  "lineId": "chai123"
}
```

### Register New User with Buddy
```json
{
  "lineUserId": "U9876543210fedcba",
  "firstName": "สมหญิง",
  "lastName": "รักดี",
  "nickname": "หญิง",
  "lineId": "ying456",
  "code": "abc12"
}
```

### Update Existing User
```json
{
  "lineUserId": "U1234567890abcdef",
  "firstName": "สมชาย",
  "lastName": "ใจดี",
  "nickname": "ชายใหม่",
  "lineId": "chai123"
}
```

## Database Schema

### User Table
```sql
CREATE TABLE Users (
    Id UUID PRIMARY KEY,
    LineUserId VARCHAR NOT NULL,
    LineDisplayName VARCHAR,
    LinePictureUrl VARCHAR,
    LineId VARCHAR,
    FirstName VARCHAR,
    LastName VARCHAR,
    Nickname VARCHAR,
    Role VARCHAR DEFAULT 'Student',
    Code VARCHAR,  -- 5-character unique code
    CreatedAt TIMESTAMP NOT NULL,
    UpdatedAt TIMESTAMP NOT NULL
);
```

### Buddy Table
```sql
CREATE TABLE Buddies (
    Id UUID PRIMARY KEY,
    UserId1 UUID NOT NULL,
    UserId2 UUID NOT NULL,
    CodeRef VARCHAR(50) NOT NULL UNIQUE,
    CreatedAt TIMESTAMP NOT NULL,
    UpdatedAt TIMESTAMP NOT NULL,
    FOREIGN KEY (UserId1) REFERENCES Users(Id),
    FOREIGN KEY (UserId2) REFERENCES Users(Id)
);
```

## Code Generation Algorithm

### GenerateCode()
1. สร้าง byte array ขนาด 5
2. ใช้ `RandomNumberGenerator.GetBytes()` เพื่อความปลอดภัย
3. แปลงแต่ละ byte เป็นตัวอักษรจากชุด `abcdefghijklmnopqrstuvwxyz0123456789`
4. ส่งคืน string ขนาด 5 ตัวอักษร

### GenerateUniqueCode()
1. รับรายการ Code ที่มีอยู่แล้ว
2. สร้าง Code ใหม่ด้วย `GenerateCode()`
3. ตรวจสอบว่าไม่ซ้ำกับ Code ที่มีอยู่
4. ทำซ้ำจนกว่าจะได้ Code ที่ไม่ซ้ำ (สูงสุด 100 ครั้ง)
5. ถ้าไม่สามารถสร้าง Code ที่ไม่ซ้ำได้ จะ throw exception

## Error Handling

### Code Already Exists
- **สาเหตุ**: Code ที่กรอกถูกใช้ไปแล้วใน Buddy system
- **การแก้ไข**: ใช้ Code อื่นหรือไม่กรอก Code

### Unable to Generate Unique Code
- **สาเหตุ**: ระบบไม่สามารถสร้าง Code ที่ไม่ซ้ำได้ (โอกาสน้อยมาก)
- **การแก้ไข**: ลองใหม่อีกครั้ง

## Security Considerations

1. **Cryptographically Secure**: ใช้ `RandomNumberGenerator` แทน `Random`
2. **Unique Constraint**: CodeRef ใน Buddy table มี unique constraint
3. **Case Insensitive**: การตรวจสอบ Code ไม่คำนึงถึงตัวพิมพ์ใหญ่-เล็ก
4. **Maximum Attempts**: จำกัดการลองสร้าง Code ที่ไม่ซ้ำ (100 ครั้ง)

## Testing

### Manual Testing
```csharp
// เรียกใช้ test function
CodeGeneratorTests.TestCodeGeneration();
```

### Expected Output
```
Testing Code Generation...
Generated Code 1: abc12
Generated Code 2: def34
Codes are different: True
Code 1 length: 5
Code 2 length: 5
Existing codes: abc12, def34, ghi56
Generated unique code: xyz89
Is unique: True
Valid format: True
```
