# Choice Correct Answer Feature Documentation

## Overview
ระบบการจัดการคำตอบที่ถูกต้องสำหรับ Choice questions ในระบบการบ้าน

## Database Schema

### Choice Entity Updates
```csharp
public class Choice
{
    // ... existing properties
    public bool IsCorrect { get; set; } = false;  // ✅ NEW
    
    // ... existing methods
    public static Choice Create(string name, int sequence, Guid homeWorkId, bool isCorrect = false)
    public void Update(string name, int sequence, bool isCorrect)
    public void MarkAsCorrect()     // ✅ NEW
    public void MarkAsIncorrect()   // ✅ NEW
}
```

## API Endpoints

### 1. สร้างการบ้านพร้อม Choice ที่มีคำตอบถูกต้อง
**POST** `/api/homework`

#### Request Body
```json
{
  "name": "การบ้านคณิตศาสตร์ บทที่ 1",
  "seq": 1,
  "subjectId": "guid",
  "description": "ทำแบบฝึกหัดหน้า 1-10",
  "isUploadMp3": false,
  "isUploadImage": false,
  "isUploadVideo": false,
  "isAnswer": true,
  "isChoice": true,
  "choices": [
    {
      "seq": 1,
      "name": "ตัวเลือก A",
      "isCorrect": true
    },
    {
      "seq": 2,
      "name": "ตัวเลือก B",
      "isCorrect": false
    },
    {
      "seq": 3,
      "name": "ตัวเลือก C",
      "isCorrect": false
    }
  ]
}
```

#### Response Success
```json
{
  "id": "guid",
  "name": "การบ้านคณิตศาสตร์ บทที่ 1",
  "sequence": 1,
  "subjectId": "guid",
  "description": "ทำแบบฝึกหัดหน้า 1-10",
  "isUploadMp3": false,
  "isUploadImage": false,
  "isUploadVideo": false,
  "isAnswer": true,
  "isChoice": true,
  "choices": [
    {
      "id": "guid",
      "sequence": 1,
      "name": "ตัวเลือก A",
      "isCorrect": true
    },
    {
      "id": "guid",
      "sequence": 2,
      "name": "ตัวเลือก B",
      "isCorrect": false
    },
    {
      "id": "guid",
      "sequence": 3,
      "name": "ตัวเลือก C",
      "isCorrect": false
    }
  ],
  "createdAt": "2024-01-01T10:00:00Z"
}
```

#### Response Errors
- `400` - MultipleCorrectAnswers: มีคำตอบถูกต้องมากกว่า 1 ตัวเลือก

---

### 2. อัปเดตการบ้านพร้อม Choice ที่มีคำตอบถูกต้อง
**PUT** `/api/homework/{id}`

#### Request Body
```json
{
  "name": "การบ้านคณิตศาสตร์ บทที่ 1 (แก้ไข)",
  "seq": 1,
  "subjectId": "guid",
  "description": "ทำแบบฝึกหัดหน้า 1-15",
  "isUploadMp3": false,
  "isUploadImage": false,
  "isUploadVideo": false,
  "isAnswer": true,
  "isChoice": true,
  "choices": [
    {
      "seq": 1,
      "name": "ตัวเลือก A (แก้ไข)",
      "isCorrect": false
    },
    {
      "seq": 2,
      "name": "ตัวเลือก B (แก้ไข)",
      "isCorrect": true
    },
    {
      "seq": 3,
      "name": "ตัวเลือก C (แก้ไข)",
      "isCorrect": false
    }
  ]
}
```

---

### 3. ดูการบ้านพร้อม Choice ที่มีคำตอบถูกต้อง
**GET** `/api/homework/{id}`

#### Response Success
```json
{
  "id": "guid",
  "name": "การบ้านคณิตศาสตร์ บทที่ 1",
  "sequence": 1,
  "subjectId": "guid",
  "description": "ทำแบบฝึกหัดหน้า 1-10",
  "isUploadMp3": false,
  "isUploadImage": false,
  "isUploadVideo": false,
  "isAnswer": true,
  "isChoice": true,
  "choices": [
    {
      "id": "guid",
      "sequence": 1,
      "name": "ตัวเลือก A",
      "isCorrect": true
    },
    {
      "id": "guid",
      "sequence": 2,
      "name": "ตัวเลือก B",
      "isCorrect": false
    },
    {
      "id": "guid",
      "sequence": 3,
      "name": "ตัวเลือก C",
      "isCorrect": false
    }
  ],
  "createdAt": "2024-01-01T10:00:00Z",
  "updatedAt": "2024-01-01T11:00:00Z",
  "subjectName": "คณิตศาสตร์"
}
```

---

### 4. ทำเครื่องหมาย Choice เป็นคำตอบถูกต้อง
**PUT** `/api/homework/{homeWorkId}/choices/{choiceId}/mark-correct`

#### Response Success
```json
{
  "id": "guid",
  "sequence": 2,
  "name": "ตัวเลือก B",
  "isCorrect": true,
  "updatedAt": "2024-01-01T12:00:00Z"
}
```

#### Response Errors
- `404` - HomeWorkNotFound: ไม่พบการบ้าน
- `404` - ChoiceNotFound: ไม่พบตัวเลือก

---

### 5. ทำเครื่องหมาย Choice เป็นคำตอบผิด
**PUT** `/api/homework/{homeWorkId}/choices/{choiceId}/mark-incorrect`

#### Response Success
```json
{
  "id": "guid",
  "sequence": 1,
  "name": "ตัวเลือก A",
  "isCorrect": false,
  "updatedAt": "2024-01-01T12:00:00Z"
}
```

---

## Teacher API Updates

### ดูรายละเอียดการส่งการบ้านของนักเรียน
**GET** `/api/teacher/homework-detail/{homeWorkId}/{studentId}`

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
    "sequence": 1,
    "isCorrect": true
  },
  "choiceSubmittedAt": "2024-01-01T10:00:00Z",
  "files": [...],
  "status": 1,
  "createdAt": "2024-01-01T10:00:00Z",
  "updatedAt": "2024-01-01T10:00:00Z"
}
```

## Business Logic

### 1. การตรวจสอบคำตอบถูกต้อง
- **Validation**: มีได้เพียง 1 คำตอบถูกต้องต่อการบ้าน 1 ชิ้น
- **Auto Correction**: เมื่อทำเครื่องหมาย Choice หนึ่งเป็นถูกต้อง จะทำเครื่องหมาย Choice อื่นๆ เป็นผิดอัตโนมัติ

### 2. การจัดการข้อมูล
```csharp
// ตรวจสอบว่ามีคำตอบถูกต้องเพียง 1 ตัวเลือก
var correctChoices = request.Choices.Count(c => c.IsCorrect);
if (correctChoices > 1)
{
    return new CreateHomeWorkResult.MultipleCorrectAnswers();
}

// สร้าง Choice พร้อมคำตอบถูกต้อง
homeWork.Choices = request.Choices.Select(choice => 
    Choice.Create(choice.Name, choice.Seq, homeWork.Id, choice.IsCorrect)
).ToList();
```

### 3. การทำเครื่องหมายคำตอบถูกต้อง
```csharp
// ทำเครื่องหมาย Choice อื่นๆ เป็นผิดก่อน
foreach (var otherChoice in homeWork.Choices.Where(c => c.Id != request.ChoiceId && c.IsActive))
{
    otherChoice.MarkAsIncorrect();
}

// ทำเครื่องหมาย Choice ที่เลือกเป็นถูกต้อง
choice.MarkAsCorrect();
```

## Database Migration

### 1. เพิ่ม Column IsCorrect
```sql
ALTER TABLE "Choices" ADD COLUMN "IsCorrect" boolean NOT NULL DEFAULT false;
```

### 2. Index สำหรับ Performance
```sql
CREATE INDEX "IX_Choices_IsCorrect" ON "Choices" ("IsCorrect");
```

## Usage Examples

### 1. สร้างการบ้านแบบ Choice พร้อมคำตอบถูกต้อง
```json
{
  "name": "ข้อสอบคณิตศาสตร์",
  "seq": 1,
  "subjectId": "123e4567-e89b-12d3-a456-426614174000",
  "isChoice": true,
  "choices": [
    {
      "seq": 1,
      "name": "2",
      "isCorrect": true
    },
    {
      "seq": 2,
      "name": "3",
      "isCorrect": false
    },
    {
      "seq": 3,
      "name": "4",
      "isCorrect": false
    }
  ]
}
```

### 2. เปลี่ยนคำตอบถูกต้อง
```
PUT /api/homework/123e4567-e89b-12d3-a456-426614174001/choices/123e4567-e89b-12d3-a456-426614174002/mark-correct
```

### 3. ดูการบ้านพร้อมคำตอบถูกต้อง
```
GET /api/homework/123e4567-e89b-12d3-a456-426614174001
```

## Error Handling

### 1. Multiple Correct Answers
- **Error**: `400 - MultipleCorrectAnswers`
- **Message**: "Only one choice can be marked as correct"
- **Cause**: มีการทำเครื่องหมายคำตอบถูกต้องมากกว่า 1 ตัวเลือก

### 2. Choice Not Found
- **Error**: `404 - ChoiceNotFound`
- **Message**: "Choice not found"
- **Cause**: ไม่พบ Choice ที่ระบุ

### 3. HomeWork Not Found
- **Error**: `404 - HomeWorkNotFound`
- **Message**: "Homework not found"
- **Cause**: ไม่พบการบ้านที่ระบุ

## Benefits

### 1. สำหรับครู
- ✅ รู้คำตอบที่ถูกต้องของแต่ละข้อ
- ✅ ตรวจสอบคำตอบของนักเรียนได้อัตโนมัติ
- ✅ ดูสถิติการตอบถูก/ผิด

### 2. สำหรับนักเรียน
- ✅ รู้ว่าตอบถูกหรือผิด
- ✅ ดูคำตอบที่ถูกต้องหลังส่ง
- ✅ เรียนรู้จากข้อผิดพลาด

### 3. สำหรับระบบ
- ✅ ตรวจสอบคำตอบอัตโนมัติ
- ✅ สร้างรายงานสถิติ
- ✅ วิเคราะห์ประสิทธิภาพการเรียนรู้
