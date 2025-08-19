# Teacher API Documentation

## Overview
Teacher APIs สำหรับครูในการดูการส่งการบ้านของนักเรียน

## Endpoints

### 1. ดูการส่งทั้งหมดของการบ้าน (Get Homework Submissions)
**GET** `/api/teacher/homework-submissions/{homeWorkId}`

ดูการส่งทั้งหมดของการบ้านที่ระบุ

#### Response Success
```json
[
  {
    "id": "guid",
    "homeWorkId": "guid",
    "studentId": "guid",
    "studentName": "สมชาย ใจดี",
    "answer": "คำตอบของนักเรียน",
    "answerSubmittedAt": "2024-01-01T10:00:00Z",
    "selectedChoiceId": "guid",
    "selectedChoiceName": "ตัวเลือก A",
    "choiceSubmittedAt": "2024-01-01T10:00:00Z",
    "files": [
      {
        "id": "guid",
        "fileName": "homework_photo.jpg",
        "fileType": "image/jpeg",
        "fileSize": 1024000,
        "category": 0,
        "filePath": "/uploads/homework_photo.jpg",
        "createdAt": "2024-01-01T10:00:00Z"
      }
    ],
    "status": 1,
    "createdAt": "2024-01-01T10:00:00Z",
    "updatedAt": "2024-01-01T10:00:00Z"
  }
]
```

#### Response Errors
- `404` - NotFound: ไม่พบการบ้าน
- `401` - Unauthorized: ไม่มีสิทธิ์เข้าถึง

---

### 2. ดูประวัติการบ้านของนักเรียน (Get Student Homework History)
**GET** `/api/teacher/student-homework/{studentId}`

ดูประวัติการส่งการบ้านทั้งหมดของนักเรียนคนหนึ่ง

#### Response Success
```json
[
  {
    "id": "guid",
    "homeWorkId": "guid",
    "studentId": "guid",
    "studentName": "สมชาย ใจดี",
    "answer": "คำตอบของนักเรียน",
    "answerSubmittedAt": "2024-01-01T10:00:00Z",
    "selectedChoiceId": "guid",
    "selectedChoiceName": "ตัวเลือก A",
    "choiceSubmittedAt": "2024-01-01T10:00:00Z",
    "files": [...],
    "status": 1,
    "createdAt": "2024-01-01T10:00:00Z",
    "updatedAt": "2024-01-01T10:00:00Z"
  }
]
```

#### Response Errors
- `404` - NotFound: ไม่พบนักเรียน
- `401` - Unauthorized: ไม่มีสิทธิ์เข้าถึง

---

### 3. ดูรายละเอียดการส่งการบ้าน (Get Homework Detail)
**GET** `/api/teacher/homework-detail/{homeWorkId}/{studentId}`

ดูรายละเอียดการส่งการบ้านของนักเรียนคนหนึ่ง

#### Response Success
```json
{
  "id": "guid",
  "homeWorkId": "guid",
  "studentId": "guid",
  "student": {
    "id": "guid",
    "firstName": "สมชาย",
    "lastName": "ใจดี",
    "lineUserId": "U1234567890",
    "code": "abc12"
  },
  "homeWork": {
    "id": "guid",
    "name": "การบ้านคณิตศาสตร์ บทที่ 1",
    "description": "ทำแบบฝึกหัดหน้า 1-10",
    "seq": 1,
    "subjectName": "คณิตศาสตร์"
  },
  "answer": "คำตอบของนักเรียน",
  "answerSubmittedAt": "2024-01-01T10:00:00Z",
  "selectedChoice": {
    "id": "guid",
    "name": "ตัวเลือก A",
    "sequence": 1
  },
  "choiceSubmittedAt": "2024-01-01T10:00:00Z",
  "files": [
    {
      "id": "guid",
      "fileName": "homework_photo.jpg",
      "fileType": "image/jpeg",
      "fileSize": 1024000,
      "category": 0,
      "filePath": "/uploads/homework_photo.jpg",
      "createdAt": "2024-01-01T10:00:00Z"
    }
  ],
  "status": 1,
  "createdAt": "2024-01-01T10:00:00Z",
  "updatedAt": "2024-01-01T10:00:00Z"
}
```

#### Response Errors
- `404` - NotFound: ไม่พบการบ้านหรือนักเรียน
- `401` - Unauthorized: ไม่มีสิทธิ์เข้าถึง

---

### 4. ดูสถิติการส่งการบ้าน (Get Homework Statistics)
**GET** `/api/teacher/homework-statistics/{homeWorkId}`

ดูสถิติการส่งการบ้าน

#### Response Success
```json
{
  "totalStudents": 50,
  "submittedCount": 45,
  "inProgressCount": 5,
  "hasAnswerCount": 40,
  "hasChoiceCount": 30,
  "hasFilesCount": 25,
  "breakdown": [
    {
      "type": "Submitted",
      "count": 45,
      "percentage": 90.0
    },
    {
      "type": "In Progress",
      "count": 5,
      "percentage": 10.0
    },
    {
      "type": "Has Answer",
      "count": 40,
      "percentage": 80.0
    },
    {
      "type": "Has Choice",
      "count": 30,
      "percentage": 60.0
    },
    {
      "type": "Has Files",
      "count": 25,
      "percentage": 50.0
    }
  ]
}
```

#### Response Errors
- `404` - NotFound: ไม่พบการบ้าน
- `401` - Unauthorized: ไม่มีสิทธิ์เข้าถึง

---

### 5. ดูนักเรียนตามวิชา (Get Students by Subject)
**GET** `/api/teacher/students-by-subject/{subjectId}`

ดูรายชื่อนักเรียนที่ส่งการบ้านในวิชาที่ระบุ

#### Response Success
```json
[
  {
    "id": "guid",
    "firstName": "สมชาย",
    "lastName": "ใจดี",
    "lineUserId": "U1234567890",
    "code": "abc12"
  },
  {
    "id": "guid",
    "firstName": "สมหญิง",
    "lastName": "รักเรียน",
    "lineUserId": "U0987654321",
    "code": "def34"
  }
]
```

#### Response Errors
- `404` - NotFound: ไม่พบวิชาหรือนักเรียน
- `401` - Unauthorized: ไม่มีสิทธิ์เข้าถึง

---

## Status Codes

### HomeWorkSubmissionStatus
- `0` - InProgress: ยังไม่ส่งอะไร
- `1` - Submitted: ส่งแล้ว (มี answer, choice, หรือ file)
- `2` - Completed: เสร็จสิ้น (สำหรับอนาคต)

### FileCategory
- `0` - Image: ภาพ
- `1` - Audio: เสียง
- `2` - Video: วิดีโอ
- `3` - Document: เอกสาร
- `4` - Other: อื่นๆ

## Business Logic

### 1. การเข้าถึงข้อมูล
- ครูสามารถดูการส่งการบ้านของนักเรียนได้
- ข้อมูลจะแสดงเฉพาะนักเรียนที่ส่งการบ้านแล้ว

### 2. การแสดงผล
- จัดเรียงตามเวลาส่ง (ล่าสุดขึ้นก่อน)
- แสดงข้อมูลครบถ้วนรวมถึงไฟล์ที่ส่ง

### 3. สถิติ
- คำนวณเปอร์เซ็นต์การส่งแต่ละประเภท
- แสดงภาพรวมการส่งการบ้าน

## Usage Examples

### 1. ดูการส่งทั้งหมดของการบ้าน
```
GET /api/teacher/homework-submissions/123e4567-e89b-12d3-a456-426614174000
```

### 2. ดูประวัติการบ้านของนักเรียน
```
GET /api/teacher/student-homework/123e4567-e89b-12d3-a456-426614174001
```

### 3. ดูรายละเอียดการส่งการบ้าน
```
GET /api/teacher/homework-detail/123e4567-e89b-12d3-a456-426614174000/123e4567-e89b-12d3-a456-426614174001
```

### 4. ดูสถิติการส่งการบ้าน
```
GET /api/teacher/homework-statistics/123e4567-e89b-12d3-a456-426614174000
```

### 5. ดูนักเรียนตามวิชา
```
GET /api/teacher/students-by-subject/123e4567-e89b-12d3-a456-426614174002
```

## Error Handling

### 1. Not Found Errors
- ตรวจสอบการมีอยู่ของข้อมูล
- ส่ง 404 สำหรับข้อมูลที่ไม่พบ

### 2. Unauthorized Errors
- ตรวจสอบสิทธิ์การเข้าถึง
- ส่ง 401 สำหรับผู้ใช้ที่ไม่มีสิทธิ์

### 3. Validation Errors
- ตรวจสอบข้อมูลก่อนประมวลผล
- ส่งข้อความแจ้งเตือนที่เหมาะสม

## Data Relationships

### 1. HomeWork → HomeWorkHistory
- การบ้านหนึ่งมีประวัติการส่งหลายรายการ
- แต่ละรายการเชื่อมโยงกับนักเรียนหนึ่งคน

### 2. HomeWorkHistory → HomeWorkHistoryFile
- ประวัติการส่งหนึ่งมีไฟล์หลายไฟล์
- ไฟล์แต่ละไฟล์มีประเภทและหมวดหมู่

### 3. User → HomeWorkHistory
- นักเรียนหนึ่งคนมีประวัติการส่งหลายรายการ
- แต่ละรายการเชื่อมโยงกับการบ้านหนึ่งชิ้น
