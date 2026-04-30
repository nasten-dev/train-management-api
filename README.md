#### ระบบนี้เป็น “basic schedule system” ที่เน้นการจัดการข้อมูล และแสดงผล แบบเบื้องต้น <br>โดยใช้ From/To เป็นตัวแทนในการตีความขาเข้า/ออก ซึ่งเหมาะสำหรับ use case ระดับเบื้องต้นตามโจทย์


### Limitation
1. ไม่สามารถแยก “เวลาเข้า” และ “เวลาออก” ได้ใน record เดียว
   - กรณีตัวอย่าง: รถไฟ "นครศรีฯ - เชียงใหม่" แต่จอดพักสถานีกรุงเทพฯ (สถานีของระบบนี้)

2. การตีความขึ้นอยู่กับสถานีปัจจุบัน (ในที่นี้คือ กรุงเทพฯ) ซึ่งไม่ได้ถูกเก็บใน database
3. Train No ยังไม่ได้มีการระบุ Pattern ที่กำหนด


### Recommendations
1. Master Data Management
   - ควรแยกข้อมูลที่มีการใช้งานซ้ำ (Master Data) ออกจากตารางหลัก เช่น จังหวัด, Gate 
     เพื่อช่วยให้สามารถจัดการ/แก้ไขข้อมูลได้จากจุดเดียว (Single Source of Truth)
   - ควรใช้ Foreign Key (Id) แทนการเก็บเป็น text เพื่อลดความซ้ำซ้อน (Data Redundancy) และป้องกันข้อมูลไม่ถูกต้อง
   
2. Data Validation
   - ควรมีการตรวจสอบข้อมูลก่อนบันทึก (ทั้งในระดับ Application และ Database)

3. เพิ่ม Logging และ Audit fields เช่น CreatedDate, UpdatedDate
4. เพิ่ม pagination / filtering ขั้นสูง


### Getting started

1. ติดตั้ง package
```bash
#path: ...\[Exam] PG .NET\TrainAPI\TrainAPI>

#Swagger
$ dotnet add TrainAPI/TrainAPI.csproj package Swashbuckle.AspNetCore

#Dapper
$ dotnet add package Dapper

#Microsoft.Data.SqlClient
$ dotnet add package Microsoft.Data.SqlClient
```