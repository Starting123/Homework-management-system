# Notification API Documentation

## Overview
Notification APIs สำหรับการส่งและจัดการการแจ้งเตือนระหว่างผู้ใช้

## Endpoints

### 1. ส่งการแจ้งเตือน Buddy (Send Buddy Notification)
**POST** `/api/notification/send-buddy-notification`

ส่งการแจ้งเตือนให้ Buddy ผ่าน Buddy Code

#### Request Body
```json
{
  "senderId": "guid",
  "buddyCode": "abc12",
  "message": "ส่งการบ้านด้วยใกล้ถึงวันส่งแล้ว!"
}
```

#### Response Success
```json
{
  "notificationId": "guid",
  "recipientId": "guid",
  "message": "ส่งการบ้านด้วยใกล้ถึงวันส่งแล้ว!",
  "buddyCode": "abc12",
  "sentAt": "2024-01-01T10:00:00Z"
}
```

#### Response Errors
- `400` - SenderNotFound: ไม่พบผู้ส่ง
- `400` - BuddyNotFound: ไม่พบ Buddy relationship
- `400` - ValidationError: ข้อผิดพลาดในการตรวจสอบ

---

### 2. ส่งการแจ้งเตือนการบ้าน (Send Homework Reminder)
**POST** `/api/notification/send-homework-reminder`

ส่งการแจ้งเตือนการบ้านใกล้ถึงกำหนดส่ง

#### Request Body
```json
{
  "userId": "guid",
  "homeworkName": "การบ้านคณิตศาสตร์ บทที่ 1",
  "dueDate": "2024-01-15T23:59:59Z"
}
```

#### Response Success
```json
{
  "notificationId": "guid",
  "userId": "guid",
  "title": "การบ้านใกล้ถึงกำหนดส่ง",
  "message": "การบ้าน 'การบ้านคณิตศาสตร์ บทที่ 1' ใกล้ถึงกำหนดส่งแล้ว (กำหนดส่ง: 15/01/2024 23:59)",
  "sentAt": "2024-01-01T10:00:00Z"
}
```

#### Response Errors
- `400` - UserNotFound: ไม่พบผู้ใช้
- `400` - ValidationError: ข้อผิดพลาดในการตรวจสอบ

---

### 3. ดูการแจ้งเตือนของผู้ใช้ (Get User Notifications)
**GET** `/api/notification/user-notifications/{userId}?isRead=false&type=1`

ดูการแจ้งเตือนของผู้ใช้ พร้อมตัวกรอง

#### Query Parameters
- `isRead` (optional): `true` หรือ `false` - กรองตามสถานะการอ่าน
- `type` (optional): `0-3` - กรองตามประเภทการแจ้งเตือน

#### Response Success
```json
[
  {
    "id": "guid",
    "userId": "guid",
    "senderId": "guid",
    "title": "การบ้านใกล้ถึงกำหนดส่ง",
    "message": "การบ้าน 'คณิตศาสตร์' ใกล้ถึงกำหนดส่งแล้ว",
    "type": 2,
    "priority": 2,
    "createdAt": "2024-01-01T10:00:00Z",
    "readAt": null,
    "isRead": false,
    "codeRef": "abc12",
    "relatedEntityId": null,
    "relatedEntityType": null,
    "sender": {
      "id": "guid",
      "firstName": "สมชาย",
      "lastName": "ใจดี",
      "lineUserId": "U1234567890"
    }
  }
]
```

#### Response Error
- `404` - NotFound: ไม่พบการแจ้งเตือน

---

### 4. ดูจำนวนการแจ้งเตือนที่ยังไม่อ่าน (Get Unread Count)
**GET** `/api/notification/unread-count/{userId}`

ดูจำนวนการแจ้งเตือนที่ยังไม่อ่านของผู้ใช้

#### Response Success
```json
{
  "count": 5
}
```

#### Response Error
- `404` - NotFound: ไม่พบผู้ใช้

---

### 5. ทำเครื่องหมายว่าอ่านแล้ว (Mark As Read)
**PUT** `/api/notification/mark-as-read/{notificationId}`

ทำเครื่องหมายว่าการแจ้งเตือนถูกอ่านแล้ว

#### Response Success
```json
{
  "success": true
}
```

#### Response Error
- `404` - NotFound: ไม่พบการแจ้งเตือน

---

### 6. ทำเครื่องหมายว่าอ่านทั้งหมดแล้ว (Mark All As Read)
**PUT** `/api/notification/mark-all-as-read/{userId}`

ทำเครื่องหมายว่าการแจ้งเตือนทั้งหมดของผู้ใช้ถูกอ่านแล้ว

#### Response Success
```json
{
  "updatedCount": 10
}
```

#### Response Error
- `404` - NotFound: ไม่พบการแจ้งเตือนที่ยังไม่อ่าน

---

### 7. ลบการแจ้งเตือน (Delete Notification)
**DELETE** `/api/notification/delete-notification/{notificationId}`

ลบการแจ้งเตือน (Soft Delete)

#### Response Success
```json
{
  "success": true
}
```

#### Response Error
- `404` - NotFound: ไม่พบการแจ้งเตือน

---

## Notification Types

### NotificationType
- `0` - General: ทั่วไป
- `1` - Buddy: จาก Buddy
- `2` - Homework: เกี่ยวกับการบ้าน
- `3` - System: จากระบบ

### NotificationPriority
- `0` - Low: ต่ำ
- `1` - Normal: ปกติ
- `2` - High: สูง
- `3` - Urgent: เร่งด่วน

## Business Logic

### 1. Buddy Notification
- ตรวจสอบว่า sender เป็นสมาชิกของ Buddy relationship
- ส่งการแจ้งเตือนให้ผู้ใช้อีกคนใน Buddy relationship
- บันทึก Buddy Code ในการแจ้งเตือน

### 2. Homework Reminder
- สร้างการแจ้งเตือนอัตโนมัติสำหรับการบ้านใกล้ถึงกำหนดส่ง
- ใช้ Priority High เพื่อให้ความสำคัญ

### 3. Notification Management
- Soft Delete สำหรับการลบการแจ้งเตือน
- บันทึกเวลาการอ่าน (ReadAt)
- จัดเรียงตามเวลาสร้าง (ล่าสุดขึ้นก่อน)

## Usage Examples

### 1. ส่งการแจ้งเตือน Buddy
```json
{
  "senderId": "123e4567-e89b-12d3-a456-426614174000",
  "buddyCode": "abc12",
  "message": "ส่งการบ้านด้วยใกล้ถึงวันส่งแล้ว!"
}
```

### 2. ส่งการแจ้งเตือนการบ้าน
```json
{
  "userId": "123e4567-e89b-12d3-a456-426614174001",
  "homeworkName": "การบ้านคณิตศาสตร์ บทที่ 1",
  "dueDate": "2024-01-15T23:59:59Z"
}
```

### 3. ดูการแจ้งเตือนที่ยังไม่อ่าน
```
GET /api/notification/user-notifications/123e4567-e89b-12d3-a456-426614174001?isRead=false
```

### 4. ดูการแจ้งเตือนจาก Buddy
```
GET /api/notification/user-notifications/123e4567-e89b-12d3-a456-426614174001?type=1
```

## Error Handling

### 1. Validation Errors
- ตรวจสอบการมีอยู่ของ User และ Buddy
- ตรวจสอบสิทธิ์ในการส่งการแจ้งเตือน

### 2. Not Found Errors
- ส่ง 404 สำหรับข้อมูลที่ไม่พบ

### 3. Database Errors
- ใช้ try-catch เพื่อจัดการข้อผิดพลาด
- ส่งข้อความแจ้งเตือนที่เหมาะสม
