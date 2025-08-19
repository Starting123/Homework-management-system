# Student API Documentation

## Overview
Student APIs สำหรับการส่งการบ้านและดูประวัติการทำการบ้าน

## Endpoints

### 1. ส่งการบ้าน (Send Homework)
**POST** `/api/student/send-homework`

ส่งการบ้านพร้อมคำตอบ ตัวเลือก และไฟล์

#### Request Body
```json
{
  "homeWorkId": "guid",
  "userId": "guid",
  "answer": "คำตอบข้อความ (ไม่บังคับ)",
  "selectedChoiceId": "guid (ไม่บังคับ)",
  "files": [
    {
      "fileName": "photo.jpg",
      "fileType": "image/jpeg",
      "fileSize": 1024000,
      "category": 0,
      "filePath": "/uploads/photo.jpg"
    }
  ]
}
```

#### File Categories
- `0` - Image (image/*)
- `1` - Audio (audio/*)
- `2` - Video (video/*)
- `3` - Document (application/*, text/*)
- `4` - Other

#### Response Success
```json
{
  "homeWorkHistoryId": "guid",
  "answer": "คำตอบข้อความ",
  "selectedChoiceId": "guid",
  "files": [
    {
      "fileId": "guid",
      "fileName": "photo.jpg",
      "fileType": "image/jpeg",
      "fileSize": 1024000,
      "category": 0,
      "filePath": "/uploads/photo.jpg"
    }
  ],
  "status": 1,
  "submittedAt": "2024-01-01T10:00:00Z"
}
```

#### Response Errors
- `400` - HomeWorkNotFound: ไม่พบการบ้าน
- `400` - UserNotFound: ไม่พบผู้ใช้
- `400` - ChoiceNotFound: ไม่พบตัวเลือก
- `400` - InvalidFileType: ประเภทไฟล์ไม่ถูกต้อง
- `400` - ValidationError: ข้อผิดพลาดในการตรวจสอบ

---

### 2. ดูประวัติการบ้าน (Get Homework History)
**GET** `/api/student/homework-history/{homeWorkId}/{userId}`

ดูประวัติการส่งการบ้านของผู้ใช้สำหรับการบ้านที่ระบุ

#### Response Success
```json
{
  "id": "guid",
  "homeWorkId": "guid",
  "userId": "guid",
  "answer": "คำตอบข้อความ",
  "answerSubmittedAt": "2024-01-01T10:00:00Z",
  "selectedChoiceId": "guid",
  "choiceSubmittedAt": "2024-01-01T10:00:00Z",
  "files": [
    {
      "id": "guid",
      "fileName": "photo.jpg",
      "fileType": "image/jpeg",
      "fileSize": 1024000,
      "category": 0,
      "filePath": "/uploads/photo.jpg",
      "createdAt": "2024-01-01T10:00:00Z"
    }
  ],
  "status": 1,
  "createdAt": "2024-01-01T10:00:00Z",
  "updatedAt": "2024-01-01T10:00:00Z"
}
```

#### Response Error
- `404` - NotFound: ไม่พบประวัติการบ้าน

---

### 3. ดูประวัติการบ้านทั้งหมดของผู้ใช้ (Get User Homework History)
**GET** `/api/student/user-homework-history/{userId}`

ดูประวัติการส่งการบ้านทั้งหมดของผู้ใช้

#### Response Success
```json
[
  {
    "id": "guid",
    "homeWorkId": "guid",
    "userId": "guid",
    "answer": "คำตอบข้อความ",
    "answerSubmittedAt": "2024-01-01T10:00:00Z",
    "selectedChoiceId": "guid",
    "choiceSubmittedAt": "2024-01-01T10:00:00Z",
    "files": [...],
    "status": 1,
    "createdAt": "2024-01-01T10:00:00Z",
    "updatedAt": "2024-01-01T10:00:00Z"
  }
]
```

#### Response Error
- `404` - NotFound: ไม่พบประวัติการบ้าน

---

### 4. ดูการส่งทั้งหมดของการบ้าน (Get Homework Submissions)
**GET** `/api/student/homework-submissions/{homeWorkId}`

ดูการส่งทั้งหมดของการบ้านที่ระบุ (สำหรับครู/ผู้ดูแล)

#### Response Success
```json
[
  {
    "id": "guid",
    "homeWorkId": "guid",
    "userId": "guid",
    "answer": "คำตอบข้อความ",
    "answerSubmittedAt": "2024-01-01T10:00:00Z",
    "selectedChoiceId": "guid",
    "choiceSubmittedAt": "2024-01-01T10:00:00Z",
    "files": [...],
    "status": 1,
    "createdAt": "2024-01-01T10:00:00Z",
    "updatedAt": "2024-01-01T10:00:00Z"
  }
]
```

#### Response Error
- `404` - NotFound: ไม่พบการส่ง

---

### 5. ดูสถิติการส่งการบ้าน (Get Submission Statistics)
**GET** `/api/student/submission-stats/{homeWorkId}`

ดูสถิติการส่งการบ้าน (สำหรับครู/ผู้ดูแล)

#### Response Success
```json
{
  "totalSubmissions": 50,
  "submittedCount": 45,
  "inProgressCount": 5,
  "hasAnswerCount": 40,
  "hasChoiceCount": 30,
  "hasFilesCount": 25
}
```

#### Response Error
- `404` - NotFound: ไม่พบการบ้าน

---

## Status Codes

### HomeWorkSubmissionStatus
- `0` - InProgress: ยังไม่ส่งอะไร
- `1` - Submitted: ส่งแล้ว (มี answer, choice, หรือ file)
- `2` - Completed: เสร็จสิ้น (สำหรับอนาคต)

## Validation Rules

### 1. การบ้าน (HomeWork)
- ต้องมีอยู่และ IsActive = true
- ต้องมี Choices ถ้าส่ง selectedChoiceId

### 2. ผู้ใช้ (User)
- ต้องมีอยู่และ IsActive = true

### 3. ตัวเลือก (Choice)
- ต้องเป็นของ HomeWork ที่ระบุ
- ต้องมี IsActive = true

### 4. ไฟล์ (Files)
- **Image**: fileType ต้องขึ้นต้นด้วย "image/"
- **Audio**: fileType ต้องขึ้นต้นด้วย "audio/"
- **Video**: fileType ต้องขึ้นต้นด้วย "video/"
- **Document**: fileType ต้องขึ้นต้นด้วย "application/" หรือ "text/"
- **Other**: รับได้ทุกประเภท

## Business Logic

### 1. การสร้างประวัติ
- ถ้ายังไม่มีประวัติ จะสร้างใหม่
- ถ้ามีแล้ว จะอัปเดตข้อมูลที่มีอยู่

### 2. การอัปเดตสถานะ
- **InProgress**: ยังไม่ส่งอะไร
- **Submitted**: ส่งแล้ว (มี answer, choice, หรือ file)

### 3. การบันทึกเวลา
- **AnswerSubmittedAt**: เวลาที่ส่งคำตอบ
- **ChoiceSubmittedAt**: เวลาที่เลือกตัวเลือก
- **CreatedAt**: เวลาที่สร้างประวัติ
- **UpdatedAt**: เวลาที่อัปเดตล่าสุด

### 4. การจัดการไฟล์
- ไฟล์จะถูกบันทึกใน HomeWorkHistoryFiles
- แต่ละไฟล์จะมี Category เพื่อแยกประเภท
- ไฟล์จะถูกเชื่อมโยงกับ HomeWorkHistory

## Error Handling

### 1. Validation Errors
- ตรวจสอบข้อมูลก่อนบันทึก
- ส่งข้อความแจ้งเตือนที่ชัดเจน

### 2. Database Errors
- ใช้ try-catch เพื่อจัดการข้อผิดพลาด
- ส่งข้อความแจ้งเตือนที่เหมาะสม

### 3. Not Found Errors
- ตรวจสอบการมีอยู่ของข้อมูล
- ส่ง 404 สำหรับข้อมูลที่ไม่พบ

## Usage Examples

### 1. ส่งคำตอบข้อความ
```json
{
  "homeWorkId": "123e4567-e89b-12d3-a456-426614174000",
  "userId": "123e4567-e89b-12d3-a456-426614174001",
  "answer": "คำตอบของฉันคือ..."
}
```

### 2. ส่งการเลือกตัวเลือก
```json
{
  "homeWorkId": "123e4567-e89b-12d3-a456-426614174000",
  "userId": "123e4567-e89b-12d3-a456-426614174001",
  "selectedChoiceId": "123e4567-e89b-12d3-a456-426614174002"
}
```

### 3. ส่งไฟล์ภาพ
```json
{
  "homeWorkId": "123e4567-e89b-12d3-a456-426614174000",
  "userId": "123e4567-e89b-12d3-a456-426614174001",
  "files": [
    {
      "fileName": "homework_photo.jpg",
      "fileType": "image/jpeg",
      "fileSize": 2048000,
      "category": 0,
      "filePath": "/uploads/homework_photo.jpg"
    }
  ]
}
```

### 4. ส่งหลายอย่างพร้อมกัน
```json
{
  "homeWorkId": "123e4567-e89b-12d3-a456-426614174000",
  "userId": "123e4567-e89b-12d3-a456-426614174001",
  "answer": "คำตอบของฉันคือ...",
  "selectedChoiceId": "123e4567-e89b-12d3-a456-426614174002",
  "files": [
    {
      "fileName": "photo.jpg",
      "fileType": "image/jpeg",
      "fileSize": 1024000,
      "category": 0,
      "filePath": "/uploads/photo.jpg"
    },
    {
      "fileName": "voice.mp3",
      "fileType": "audio/mpeg",
      "fileSize": 2048000,
      "category": 1,
      "filePath": "/uploads/voice.mp3"
    }
  ]
}
```
