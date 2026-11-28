# Library Management System

A Windows desktop application prototype developed as a team university project in January 2022. It demonstrates object-oriented programming and event-driven interface design through common library administration workflows.

**Technologies:** C# · Windows Forms · .NET Framework 4.7.2 · Visual Studio · UML

## Overview

The project explores how a graphical interface can help librarians access book, student, employee and borrowing information. The application opens with a demonstration login and provides a main menu for navigating its management screens.

![Main menu](docs/screenshots/main-menu.jpg)

## Key features

- **Book management:** book entry form and sample catalog with title, ISBN and author.
- **Student management:** student entry form and sample student records.
- **Librarian management:** employee entry form, sample records and salary calculation based on working hours.
- **Issued books:** display of sample borrowing records, quantities and borrowing periods.
- **Volunteer management:** sample volunteer records and a work-hours-based discount calculation.
- **Input handling:** numeric parsing and error messages in entry forms.

### Book catalog

![Book catalog](docs/screenshots/book-catalog.jpg)

### Data entry interfaces

| Add book | Add student | Add librarian |
| --- | --- | --- |
| ![Add book](docs/screenshots/add-book.jpg) | ![Add student](docs/screenshots/add-student.jpg) | ![Add librarian](docs/screenshots/add-librarian.jpg) |

## Object-oriented design

The original class hierarchy demonstrates inheritance, abstract methods, properties, constructors and method overriding. `Employee` is an abstract base class; `Librarians` implements its salary calculation. `Student` is the base class for `Volunteer` and `Books` in the original academic design. `BooksIssued` and `BooksReturned` extend the book hierarchy with quantity adjustment methods.

![Original UML class diagram](docs/class-diagram.jpg)

## Getting started

1. On Windows, install Visual Studio with the **.NET desktop development** workload and the .NET Framework 4.7.2 targeting pack.
2. Open `src/LIBRARYFinalll.sln`.
3. Build the solution and press F5 to run it.
4. Use the original demonstration login: username `admin`, password `123`.

No external database or NuGet dependencies are declared in the project file. The application has not been rebuilt or runtime-tested during this archival cleanup.

## Project structure

```text
src/                 Visual Studio solution and C# source
  Form*.cs           UI logic and event handlers
  Form*.Designer.cs  Windows Forms layouts
  Form*.resx         UI resources
  Properties/        Project metadata and settings
docs/
  screenshots/       Selected original interface screenshots
  class-diagram.jpg  Original UML diagram
```

## Scope and limitations

This is an academic prototype, not a production library system. Records are hardcoded in the display forms; the entry forms parse inputs and show confirmation messages but do not save records. Book quantity adjustment methods exist in the model but are not exposed as a complete checkout/return workflow. The login uses hardcoded demonstration credentials and is not secure authentication.

The archive was cleaned for portfolio presentation: generated build files and unused duplicate class files were excluded, personal details in sample records were replaced with synthetic placeholders, and screenshots containing personal details were omitted. Original application logic and layouts were otherwise retained. Original graphical assets are retained for review; their redistribution permissions have not been verified.

## Team

- Zyad Shrin
- Sherif Khaled
- Moez Rashed

Team attribution follows the original project report. Individual responsibilities were not documented in the supplied materials.
