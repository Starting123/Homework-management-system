# User Form Page Documentation

## Overview
หน้าแบบฟอร์มสำหรับกรอกข้อมูลผู้ใช้และสร้าง Buddy relationship ผ่านระบบ Code

## Features

### 1. ข้อมูลส่วนตัว (Required)
- **ชื่อ**: ชื่อจริงของผู้ใช้
- **นามสกุล**: นามสกุลของผู้ใช้  
- **ชื่อเล่น**: ชื่อเล่นของผู้ใช้
- **Line ID**: Line ID ของผู้ใช้

### 2. Buddy System (Optional)
- **รหัสเพื่อน**: รหัส 5 ตัวอักษรของเพื่อนที่ต้องการสร้าง Buddy relationship

## Form Validation

### Required Fields
- ชื่อ (ไม่สามารถเว้นว่างได้)
- นามสกุล (ไม่สามารถเว้นว่างได้)
- ชื่อเล่น (ไม่สามารถเว้นว่างได้)
- Line ID (ไม่สามารถเว้นว่างได้)

### Optional Code Field
- **ความยาว**: ต้องมี 5 ตัวอักษร (ถ้ากรอก)
- **รูปแบบ**: ตัวอักษรพิมพ์เล็ก (a-z) และตัวเลข (0-9) เท่านั้น
- **การแปลง**: ตัวอักษรจะถูกแปลงเป็นพิมพ์เล็กอัตโนมัติ
- **การจำกัด**: รับได้เฉพาะตัวอักษรและตัวเลข

## UI Components

### Form Fields
- **OutlineInputBorder**: ขอบมน 12px
- **Focused Border**: สีหลัก (AppColors.primary) ความหนา 2px
- **Prefix Icons**: ไอคอนที่เหมาะสมสำหรับแต่ละฟิลด์

### Section Divider
- **Buddy System**: แบ่งส่วนด้วยเส้นและข้อความ
- **สี**: ใช้สีข้อความรอง (AppColors.textSecondary)

### Submit Button
- **Loading State**: แสดง CircularProgressIndicator ขณะส่งข้อมูล
- **Disabled State**: ปิดการใช้งานขณะโหลด
- **Success Message**: แสดงข้อความเมื่อสร้าง Buddy สำเร็จ

## API Integration

### SubmitFormRequest
```dart
{
  "lineUserId": "string",
  "firstName": "string", 
  "lastName": "string",
  "nickname": "string",
  "lineId": "string",
  "code": "string?" // Optional
}
```

### Response Handling
1. **Success**: สร้างผู้ใช้ใหม่ + Code ใหม่
2. **Buddy Created**: สร้างผู้ใช้ใหม่ + Code ใหม่ + Buddy relationship
3. **Code Already Exists**: แสดงข้อความ "ไม่สามารถใช้รหัสนี้ได้"

## Error Messages

### Validation Errors
- "กรุณากรอกชื่อ"
- "กรุณากรอกนามสกุล" 
- "กรุณากรอกชื่อเล่น"
- "กรุณากรอก Line ID"
- "รหัสต้องมี 5 ตัวอักษร"
- "รหัสต้องเป็นตัวอักษรพิมพ์เล็กและตัวเลขเท่านั้น"

### API Errors
- "ไม่สามารถใช้รหัสนี้ได้" (Code already exists)
- "สร้าง Buddy relationship สำเร็จ!" (Buddy created)

## Code Generation

### Automatic Code Generation
- **รูปแบบ**: 5 ตัวอักษร (a-z, 0-9)
- **ความปลอดภัย**: ใช้ RandomNumberGenerator
- **ความไม่ซ้ำ**: ตรวจสอบไม่ให้ซ้ำกับ Code ที่มีอยู่

### Code Validation
```dart
// Client-side validation
RegExp(r'^[a-z0-9]{5}$').hasMatch(value)

// Server-side validation
- ตรวจสอบความซ้ำใน Buddy system
- สร้าง Code ใหม่ที่ไม่ซ้ำ
```

## Navigation Flow

1. **Login**: ผู้ใช้เข้าสู่ระบบผ่าน Line
2. **Form**: กรอกข้อมูลส่วนตัว + รหัสเพื่อน (ถ้ามี)
3. **Success**: ไปยังหน้า Home
4. **Error**: แสดงข้อความ error และอยู่ที่หน้า Form

## Dependencies

- **GetX**: State management และ Navigation
- **Dio**: HTTP client สำหรับ API calls
- **Flutter Services**: Text input formatting

## Files Modified

1. **user_form_page.dart**: หน้าแบบฟอร์มหลัก
2. **user_controller.dart**: Controller สำหรับจัดการข้อมูล
3. **user_service.dart**: Service สำหรับเรียก API
4. **submit_form_response_model.dart**: Model สำหรับ response
5. **user_model.dart**: Model สำหรับข้อมูลผู้ใช้
