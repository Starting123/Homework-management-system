# HomeWork API Documentation

## Overview
API สำหรับจัดการการบ้าน (Homework) พร้อมกับตัวเลือก (choices) และฟีเจอร์การอัพโหลดไฟล์ต่างๆ

## Endpoints

### 1. Create Homework
`POST /api/homework`

สร้างการบ้านใหม่พร้อมกับตัวเลือก (choices) ตามเงื่อนไขที่กำหนด

#### Request Body
```json
{
  "name": "string",
  "seq": 1,
  "subjectId": "guid",
  "description": "string (optional)",
  "isUploadMp3": false,
  "isUploadImage": false,
  "isUploadVideo": false,
  "isAnswer": false,
  "isChoice": false,
  "choices": [
    {
      "seq": 1,
      "name": "string"
    }
  ]
}
```

#### Response
```json
{
  "id": "guid",
  "name": "string",
  "sequence": 1,
  "subjectId": "guid",
  "description": "string",
  "isUploadMp3": false,
  "isUploadImage": false,
  "isUploadVideo": false,
  "isAnswer": false,
  "isChoice": false,
  "choices": [
    {
      "id": "guid",
      "sequence": 1,
      "name": "string"
    }
  ],
  "createdAt": "2024-01-01T00:00:00Z"
}
```

---

### 2. Get Homework List
`GET /api/homework`

ดึงรายการการบ้านทั้งหมด หรือกรองตามวิชา

#### Query Parameters
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| subjectId | Guid | No | กรองตาม ID ของวิชา |

#### Examples
```
GET /api/homework                    // ดึงการบ้านทั้งหมด
GET /api/homework?subjectId=123...   // ดึงการบ้านเฉพาะวิชา
```

#### Response
```json
[
  {
    "id": "guid",
    "name": "string",
    "sequence": 1,
    "subjectId": "guid",
    "description": "string",
    "isUploadMp3": false,
    "isUploadImage": false,
    "isUploadVideo": false,
    "isAnswer": false,
    "isChoice": false,
    "choices": [
      {
        "id": "guid",
        "sequence": 1,
        "name": "string"
      }
    ],
    "createdAt": "2024-01-01T00:00:00Z",
    "updatedAt": "2024-01-01T00:00:00Z",
    "subjectName": "string"
  }
]
```

---

### 3. Get Homework by ID
`GET /api/homework/{id}`

ดึงข้อมูลการบ้านตาม ID

#### Path Parameters
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| id | Guid | Yes | ID ของการบ้าน |

#### Response
```json
{
  "id": "guid",
  "name": "string",
  "sequence": 1,
  "subjectId": "guid",
  "description": "string",
  "isUploadMp3": false,
  "isUploadImage": false,
  "isUploadVideo": false,
  "isAnswer": false,
  "isChoice": false,
  "choices": [
    {
      "id": "guid",
      "sequence": 1,
      "name": "string"
    }
  ],
  "createdAt": "2024-01-01T00:00:00Z",
  "updatedAt": "2024-01-01T00:00:00Z",
  "subjectName": "string"
}
```

---

### 4. Update Homework
`PUT /api/homework/{id}`

อัปเดตข้อมูลการบ้าน

#### Path Parameters
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| id | Guid | Yes | ID ของการบ้าน |

#### Request Body
```json
{
  "name": "string",
  "seq": 1,
  "subjectId": "guid",
  "description": "string (optional)",
  "isUploadMp3": false,
  "isUploadImage": false,
  "isUploadVideo": false,
  "isAnswer": false,
  "isChoice": false,
  "choices": [
    {
      "seq": 1,
      "name": "string"
    }
  ]
}
```

#### Response
```json
{
  "id": "guid",
  "name": "string",
  "sequence": 1,
  "subjectId": "guid",
  "description": "string",
  "isUploadMp3": false,
  "isUploadImage": false,
  "isUploadVideo": false,
  "isAnswer": false,
  "isChoice": false,
  "choices": [
    {
      "id": "guid",
      "sequence": 1,
      "name": "string"
    }
  ],
  "createdAt": "2024-01-01T00:00:00Z",
  "updatedAt": "2024-01-01T00:00:00Z"
}
```

---

### 5. Delete Homework
`DELETE /api/homework/{id}`

ลบการบ้าน (Soft Delete)

#### Path Parameters
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| id | Guid | Yes | ID ของการบ้าน |

#### Response
```json
{
  "message": "Homework deleted successfully"
}
```

---

## Parameters

### Common Parameters
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| name | string | Yes | ชื่อการบ้าน |
| seq | int | Yes | ลำดับการบ้าน (ต้องไม่ซ้ำในวิชาเดียวกัน) |
| subjectId | Guid | Yes | ID ของวิชา |
| description | string | No | รายละเอียดการบ้าน |
| isUploadMp3 | boolean | Yes | อนุญาตให้อัพโหลดไฟล์เสียง |
| isUploadImage | boolean | Yes | อนุญาตให้อัพโหลดรูปภาพ |
| isUploadVideo | boolean | Yes | อนุญาตให้อัพโหลดวิดีโอ |
| isAnswer | boolean | Yes | อนุญาตให้เขียนคำตอบ |
| isChoice | boolean | Yes | เป็นข้อสอบแบบเลือกตอบ |
| choices | array | No | ตัวเลือก (ต้องมีเมื่อ isChoice = true) |

### Choice Object
| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| seq | int | Yes | ลำดับตัวเลือก (ต้องไม่ซ้ำ) |
| name | string | Yes | ชื่อตัวเลือก |

## Validation Rules

1. **Sequence Uniqueness**: `seq` ต้องไม่ซ้ำเมื่ออยู่ในวิชาเดียวกัน
2. **Subject Existence**: `subjectId` ต้องมีอยู่ในระบบและเป็น active
3. **Choices Validation** (เมื่อ `isChoice = true`):
   - ต้องมี choices อย่างน้อย 1 ตัวเลือก
   - สูงสุด 5 ตัวเลือก
   - `seq` ของแต่ละ choice ต้องไม่ซ้ำกัน

## Error Responses

### 400 Bad Request
```json
{
  "message": "Sequence already exists for this subject"
}
```
```json
{
  "message": "Maximum 5 choices allowed"
}
```
```json
{
  "message": "Choice sequence numbers must be unique"
}
```

### 404 Not Found
```json
{
  "message": "Homework not found"
}
```
```json
{
  "message": "Subject not found"
}
```

## Example Usage

### Creating a Simple Homework
```json
{
  "name": "การบ้านคณิตศาสตร์ บทที่ 1",
  "seq": 1,
  "subjectId": "12345678-1234-1234-1234-123456789012",
  "description": "ทำแบบฝึกหัดหน้า 10-15",
  "isUploadMp3": false,
  "isUploadImage": true,
  "isUploadVideo": false,
  "isAnswer": true,
  "isChoice": false,
  "choices": null
}
```

### Creating a Multiple Choice Homework
```json
{
  "name": "แบบทดสอบวิทยาศาสตร์",
  "seq": 2,
  "subjectId": "12345678-1234-1234-1234-123456789012",
  "description": "เลือกคำตอบที่ถูกต้อง",
  "isUploadMp3": false,
  "isUploadImage": false,
  "isUploadVideo": false,
  "isAnswer": false,
  "isChoice": true,
  "choices": [
    {
      "seq": 1,
      "name": "ก. ตัวเลือกที่ 1"
    },
    {
      "seq": 2,
      "name": "ข. ตัวเลือกที่ 2"
    },
    {
      "seq": 3,
      "name": "ค. ตัวเลือกที่ 3"
    },
    {
      "seq": 4,
      "name": "ง. ตัวเลือกที่ 4"
    }
  ]
}
```

## Features

### Upload Options
เมื่อเลือก `isUploadMp3`, `isUploadImage`, หรือ `isUploadVideo` เป็น `true` การบ้านนั้นจะสามารถ:
- **isUploadMp3**: รับไฟล์เสียง (.mp3, .wav, etc.)
- **isUploadImage**: รับไฟล์รูปภาพ (.jpg, .png, .gif, etc.)
- **isUploadVideo**: รับไฟล์วิดีโอ (.mp4, .avi, .mov, etc.)

### Answer Option
เมื่อเลือก `isAnswer` เป็น `true` การบ้านนั้นจะสามารถ:
- รับข้อความยาวๆ เป็นคำตอบ
- รองรับการเขียนคำตอบแบบ essay

### Choice Option
เมื่อเลือก `isChoice` เป็น `true` การบ้านนั้นจะ:
- ต้องมี choices อย่างน้อย 1 ตัวเลือก
- สูงสุด 5 ตัวเลือก
- แต่ละ choice ต้องมี seq ที่ไม่ซ้ำกัน

### Filtering
- **GetList**: สามารถกรองตาม `subjectId` เพื่อดึงการบ้านเฉพาะวิชา
- **Sorting**: เรียงลำดับตามชื่อวิชา และลำดับการบ้าน

### Soft Delete
- การลบการบ้านจะใช้ Soft Delete (ตั้งค่า `IsActive = false`)
- ข้อมูลจะยังคงอยู่ในฐานข้อมูลแต่จะไม่แสดงในรายการ
