# 🧠 Student Management System – Clean Architecture (VB.NET)

تطبيق سطح مكتب تعليمي متقدم لإدارة الطلاب
تم تطويره باستخدام **VB.NET – Windows Forms**
ويركّز على **تصميم معماري احترافي + أنماط التصميم (Design Patterns) + مبادئ SOLID**

> 🎯 الهدف من المشروع ليس فقط CRUD
> بل **تعلم كيف تُبنى أنظمة Backend نظيفة وقابلة للتوسعة والتبديل**
✅ يطبق Clean Architecture بشكل فعلي
✅ Repository Pattern
✅ Adapter Pattern
✅ Bridge Pattern
✅ Factory Pattern
✅ Dependency Injection
✅ DIP + OCP + SRP + LSP
✅ تبديل التخزين ديناميكيًا (CSV / Legacy)
✅ Settings.txt لحفظ الإعدادات
✅ Controller Layer كوسيط بين UI و BLL
---

## 🚀 فكرة المشروع

نظام لإدارة الطلاب يسمح بـ:

* إضافة طالب
* قراءة طالب
* تعديل
* حذف
* عرض جميع الطلاب

لكن المميز هنا هو:

✅ إمكانية **تغيير مصدر التخزين بدون تعديل أي كود في المنطق أو الواجهة**

يمكنك التبديل بين:

* CSV Storage
* Legacy Storage (نظام قديم)

بضغطة واحدة من ComboBox فقط.

---

## ✨ المميزات

### 📦 إدارة الطلاب

* CRUD كامل
* عرض في DataGridView
* تحميل البيانات مباشرة

### 🔄 تبديل التخزين ديناميكيًا

يمكن اختيار نوع التخزين أثناء التشغيل:

* CSV
* Legacy System

والنظام يعيد بناء الـ Controller تلقائيًا.

### ⚙️ حفظ الإعدادات

* يتم حفظ نوع التخزين في ملف:

```
Settings.txt
```

* يتم تحميله تلقائيًا عند تشغيل البرنامج

### 🧩 فصل كامل بين الطبقات

* UI لا تعرف شيئًا عن التخزين
* BLL لا تعرف نوع قاعدة البيانات
* كل شيء يعتمد على Interfaces فقط

---

## 🧠 المفاهيم المعمارية المطبقة

هذا المشروع يركز بقوة على **Backend Architecture** وليس فقط الواجهة.

### ✅ SOLID Principles

* SRP – فصل المسؤوليات
* OCP – إضافة تنفيذ جديد بدون تعديل الكود القديم
* LSP – استبدال التنفيذ دون كسر النظام
* DIP – الاعتماد على التجريد

---

### ✅ Design Patterns المستخدمة

| النمط                | لماذا استخدمناه              |
| -------------------- | ---------------------------- |
| Repository Pattern   | عزل منطق التخزين             |
| Adapter Pattern      | دعم نظام Legacy قديم         |
| Bridge Pattern       | فصل التجريد عن التنفيذ       |
| Factory Pattern      | إنشاء التنفيذ ديناميكيًا     |
| Dependency Injection | حقن التبعيات عبر Constructor |
| Controller Layer     | وسيط بين UI و BLL            |

---

## 🏗️ الهيكل المعماري (Architecture)

```
📦 LAERN_USE
┣ 📂 UI (Forms)
┃ ┗ Form1
┣ 📂 BLL
┃ ┣ Controller
┃ ┣ Services
┃ ┣ Interfaces
┃ ┣ Factories
┃ ┣ Adapter
┃ ┗ Enums
┣ 📂 DomainModels
┃ ┗ STUDENT4
┣ 📂 ExternalSources (Legacy / CSV)
┣ 📄 Settings.txt
┗ 📄 README.md
```

---

## 🔄 تدفق البيانات (Data Flow)

```
Form (UI)
   ↓
StudentController
   ↓
StudentService (BLL)
   ↓
IStudentRepository (Interface)
   ↓
[ CsvRepository | LegacyAdapter ]
   ↓
Storage
```

> 🎯 لاحظ أن كل طبقة لا تعرف تفاصيل الطبقة التي تحتها

---

## 🧩 التقنيات المستخدمة

| التقنية              | الاستخدام      |
| -------------------- | -------------- |
| VB.NET               | لغة البرمجة    |
| Windows Forms        | واجهة المستخدم |
| OOP                  | تصميم الكود    |
| Interfaces           | العقود         |
| Dependency Injection | حقن التبعيات   |
| CSV File             | تخزين حديث     |
| Legacy Storage       | نظام قديم      |
| DataGridView         | عرض البيانات   |

---

## ⚙️ كيفية التشغيل

### المتطلبات

* Visual Studio 2022+
* .NET Framework

### الخطوات

```bash
git clone <repo-link>
افتح LAERN_USE.sln
Run ▶
```

### تغيير نوع التخزين

من داخل التطبيق:

```
ComboBox → CSV / Legacy
```

---

## 📚 أمثلة من الأنماط داخل الكود

### Repository

```vb
Public Interface IStudentRepository
```

### Adapter

```vb
LegacyStorageAdapter
```

### Factory

```vb
StudentServiceFactory.Create(mode)
```

### Dependency Injection

```vb
Public Sub New(repo As IStudentRepository)
```

---

## 🎓 ما الذي تعلمته من المشروع؟

* بناء طبقات نظيفة (Layered Architecture)
* تطبيق SOLID عمليًا
* تصميم أنظمة قابلة للتبديل (Plug & Play Storage)
* دعم الأنظمة القديمة عبر Adapter
* كتابة كود قابل للاختبار والتوسعة
* التفكير كباك إند وليس كمبرمج واجهات فقط

---

## 🚀 أفكار للتطوير مستقبلًا

* إضافة SQL Server Repository
* إضافة JSON Storage
* Logging System
* Unit Testing
* Generic Repository
* استخدام MVVM أو MVP
* تصدير Excel

---

## 👨‍💻 المطوّر

**أسامة العميسي**
Backend Desktop Developer – VB.NET

مهتم بـ:

* Clean Architecture
* Design Patterns
* Desktop Backend Systems
* SOLID Principles

GitHub: (https://github.com/osamh511)

---

## ⭐ الهدف من المشروع

هذا المشروع هو **عرض عملي لكيفية بناء نظام قابل للتوسعة باستخدام أفضل الممارسات المعمارية**
ومناسب جدًا للتعلم أو للعرض في Portfolio.

إذا أفادك المشروع لا تنس ⭐
