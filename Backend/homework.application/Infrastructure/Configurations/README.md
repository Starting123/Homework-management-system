# Entity Configuration Documentation

## Overview
เอกสารนี้แสดงรายการ Entity ทั้งหมดและ Configuration ที่เกี่ยวข้อง

## Entity Configuration Status

### ✅ Configured Entities

#### 1. User Entity
- **File**: `UserConfiguration.cs`
- **Properties**: Id, LineUserId, LineDisplayName, LinePictureUrl, LineId, FirstName, LastName, Nickname, Role, Code, CreatedAt, UpdatedAt
- **Relationships**: None
- **Indexes**: LineUserId (Unique)

#### 2. Buddy Entity
- **File**: `BuddyConfiguration.cs`
- **Properties**: Id, UserId1, UserId2, CodeRef, CreatedAt, UpdatedAt
- **Relationships**: 
  - User1 (ForeignKey: UserId1)
  - User2 (ForeignKey: UserId2)
- **Indexes**: CodeRef (Unique)

#### 3. Subject Entity
- **File**: `SubjectConfiguration.cs`
- **Properties**: Id, Name, CreatedAt, UpdatedAt, IsActive
- **Relationships**: None
- **Indexes**: None

#### 4. HomeWork Entity
- **File**: `HomeWorkConfiguration.cs`
- **Properties**: Id, Name, Description, Sequence, Answer, SubjectId, CreatedAt, UpdatedAt, IsActive, IsUploadMp3, IsUploadImage, IsUploadVideo, IsAnswer, IsChoice
- **Relationships**:
  - Subject (ForeignKey: SubjectId)
  - HomeWorkFiles (One-to-Many)
  - Choices (One-to-Many)
- **Indexes**: None

#### 5. HomeWorkFiles Entity
- **File**: `HomeWorkFilesConfiguration.cs`
- **Properties**: Id, FileName, FileType, FileSize, HomeWorkId, CreatedAt, UpdatedAt, IsActive
- **Relationships**:
  - HomeWork (ForeignKey: HomeWorkId)
- **Indexes**: HomeWorkId

#### 6. Choice Entity
- **File**: `ChoiceConfiguration.cs` ✅ **NEW**
- **Properties**: Id, Name, Sequence, HomeWorkId, CreatedAt, UpdatedAt, IsActive
- **Relationships**:
  - HomeWork (ForeignKey: HomeWorkId)
- **Indexes**: 
  - HomeWorkId
  - Composite Index: HomeWorkId + Sequence (Unique)

#### 7. HomeWorkHistory Entity
- **File**: `HomeWorkHistoryConfiguration.cs` ✅ **NEW**
- **Properties**: Id, HomeWorkId, UserId, Answer, AnswerSubmittedAt, SelectedChoiceId, ChoiceSubmittedAt, Status, CreatedAt, UpdatedAt, IsActive
- **Relationships**:
  - HomeWork (ForeignKey: HomeWorkId)
  - User (ForeignKey: UserId)
  - SelectedChoice (ForeignKey: SelectedChoiceId)
  - HistoryFiles (One-to-Many)
- **Indexes**: 
  - HomeWorkId, UserId, Status, CreatedAt
  - Composite Index: HomeWorkId + UserId (Unique)

#### 8. HomeWorkHistoryFile Entity
- **File**: `HomeWorkHistoryFileConfiguration.cs` ✅ **NEW**
- **Properties**: Id, HomeWorkHistoryId, FileName, FileType, FileSize, Category, FilePath, CreatedAt, UpdatedAt, IsActive
- **Relationships**:
  - HomeWorkHistory (ForeignKey: HomeWorkHistoryId)
- **Indexes**: 
  - HomeWorkHistoryId, Category, CreatedAt, FileType

## Database Schema Summary

### Tables
1. **Users** - ข้อมูลผู้ใช้
2. **Buddies** - ความสัมพันธ์ระหว่างผู้ใช้
3. **Subjects** - ข้อมูลวิชา
4. **HomeWorks** - ข้อมูลการบ้าน
5. **HomeWorkFiles** - ไฟล์ที่แนบกับการบ้าน
6. **Choices** - ตัวเลือกสำหรับการบ้านแบบเลือกตอบ
7. **HomeWorkHistories** - ประวัติการส่งการบ้านของผู้ใช้
8. **HomeWorkHistoryFiles** - ไฟล์ที่ส่งในการบ้านของผู้ใช้

### Key Relationships
- **User ↔ Buddy**: Many-to-Many through Buddy table
- **Subject → HomeWork**: One-to-Many
- **HomeWork → HomeWorkFiles**: One-to-Many
- **HomeWork → Choices**: One-to-Many
- **HomeWork → HomeWorkHistory**: One-to-Many (through User)
- **User → HomeWorkHistory**: One-to-Many
- **HomeWorkHistory → HomeWorkHistoryFile**: One-to-Many
- **Choice → HomeWorkHistory**: One-to-Many (SelectedChoice)

### Important Indexes
- **LineUserId** (Users): Unique - สำหรับการค้นหาผู้ใช้
- **CodeRef** (Buddies): Unique - สำหรับการค้นหา Buddy code
- **HomeWorkId** (HomeWorkFiles): สำหรับการค้นหาไฟล์ของการบ้าน
- **HomeWorkId** (Choices): สำหรับการค้นหาตัวเลือกของการบ้าน
- **HomeWorkId + Sequence** (Choices): Unique - ป้องกัน sequence ซ้ำ
- **HomeWorkId + UserId** (HomeWorkHistories): Unique - ป้องกันการส่งซ้ำ
- **HomeWorkHistoryId** (HomeWorkHistoryFiles): สำหรับการค้นหาไฟล์ที่ส่ง
- **Category** (HomeWorkHistoryFiles): สำหรับการค้นหาไฟล์ตามประเภท

## Configuration Features

### Common Patterns
- **Soft Delete**: IsActive property สำหรับทุก entity
- **Audit Trail**: CreatedAt, UpdatedAt สำหรับทุก entity
- **Cascade Delete**: ลบข้อมูลที่เกี่ยวข้องเมื่อลบ parent
- **Restrict Delete**: ป้องกันการลบ Subject เมื่อมีการบ้านที่ใช้อยู่

### Validation Rules
- **Required Fields**: ตรวจสอบฟิลด์ที่จำเป็น
- **String Length**: จำกัดความยาวของ string fields
- **Unique Constraints**: ป้องกันข้อมูลซ้ำ
- **Foreign Key Constraints**: รักษาความสมบูรณ์ของข้อมูล

## Migration Notes

### Recent Changes
1. **Added ChoiceConfiguration**: สร้าง configuration สำหรับ Choice entity
2. **Updated Choice Entity**: เพิ่ม CreatedAt, UpdatedAt, IsActive properties
3. **Updated ApplicationDbContext**: เพิ่ม DbSet<Choice>
4. **Enhanced HomeWorkFilesConfiguration**: เพิ่ม IsActive property และ index
5. **Added HomeWorkHistoryConfiguration**: สร้าง configuration สำหรับ HomeWorkHistory entity
6. **Added HomeWorkHistoryFileConfiguration**: สร้าง configuration สำหรับ HomeWorkHistoryFile entity
7. **Updated ApplicationDbContext**: เพิ่ม DbSet<HomeWorkHistory> และ DbSet<HomeWorkHistoryFile>
8. **Created HomeWorkHistoryService**: Service สำหรับจัดการประวัติการส่งการบ้าน

### Next Steps
1. **Create Migration**: `dotnet ef migrations add AddChoiceConfiguration`
2. **Update Database**: `dotnet ef database update`
3. **Test Relationships**: ตรวจสอบการทำงานของ relationships
