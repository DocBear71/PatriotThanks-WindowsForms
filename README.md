# Patriot Thanks - Windows Forms Edition

A Windows Forms desktop application designed to help veterans, active-duty military personnel, first responders, and their families discover local businesses offering special incentives and discounts.

> **📌 Note**: This is the original .NET I version of Patriot Thanks using Windows Forms and CSV file storage. For the updated WPF version with SQL Server, see: [PatriotThanks](https://github.com/DocBear71/PatriotThanks)

## 📋 Project Overview

This was developed as a .NET Development I semester project, demonstrating foundational C# programming skills and Windows Forms development. The application serves as a bridge between military communities and supportive local businesses, making it easy to find and utilize available discounts and benefits.

### Evolution Note

This project evolved into a more advanced WPF application with SQL Server backend for .NET Development II. This repository represents the initial implementation and demonstrates the progression of skills and architectural understanding.

## ✨ Key Features

- **User Authentication**: Basic login system with role-based access
- **Business Search**: Search and filter local businesses by type and location
- **Incentive Discovery**: Browse available discounts and special offers
- **Business Management**: Add and manage business information
- **CSV Data Storage**: Lightweight file-based data persistence
- **Windows Forms UI**: Traditional desktop interface design

## 🏗️ Architecture

This application uses a simplified architecture appropriate for introductory .NET development:

### Solution Projects (4 projects)

1. **DataAccessLayer** - CSV file operations and data persistence
2. **DataDomain** - Data models and business objects  
3. **LogicLayer** - Business logic and validation
4. **PresentationLayer** - Windows Forms user interface

### Key Technologies

- **C# / .NET Framework**
- **Windows Forms** - User interface framework
- **CSV Files** - Data storage format
- **File I/O** - Data persistence mechanism

## 📊 Data Storage

Unlike the SQL Server version, this application uses CSV files for data storage:

### Data Files Structure
- `businesses.csv` - Business information
- `incentives.csv` - Discount and benefit details
- `users.csv` - User accounts and authentication
- And other supporting CSV files for lookup data

**Advantages of this approach:**
- ✅ Simple deployment (no database setup required)
- ✅ Portable (runs anywhere with .NET Framework)
- ✅ Easy to inspect data (open CSV in Excel)
- ✅ Good learning foundation before moving to databases

**Limitations (addressed in WPF version):**
- No concurrent access support
- Limited query capabilities
- No referential integrity enforcement
- Slower with large datasets

## 🚀 Getting Started

### Prerequisites

- Visual Studio 2022 or later
- .NET Framework 4.8 or later

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/DocBear71/PatriotThanks-WindowsForms.git
   cd PatriotThanks-WindowsForms
   ```

2. **Open the solution**
   - Open `PatriotThanks.sln` in Visual Studio
   - Restore NuGet packages if needed
   - Build the solution (Ctrl+Shift+B)

3. **Run the application**
   - Set `PresentationLayer` as the startup project
   - Press F5 to run

### Sample Data

The repository includes sample CSV files with test data:
- Sample businesses across multiple states
- Various incentive types and offers
- Test user accounts with different access levels

## 🎯 Project Goals & Learning Outcomes

This project demonstrated mastery of:

### .NET Fundamentals
- ✅ Object-oriented programming in C#
- ✅ Windows Forms development
- ✅ Event-driven programming
- ✅ File I/O operations

### Software Architecture
- ✅ Multi-project solution structure
- ✅ Separation of concerns (3-tier architecture)
- ✅ Data abstraction layers
- ✅ Code organization and modularity

### Data Management
- ✅ CSV file parsing and generation
- ✅ Data validation
- ✅ CRUD operations
- ✅ Basic data persistence

### User Interface Design
- ✅ Windows Forms controls and layouts
- ✅ Input validation and error handling
- ✅ User experience considerations
- ✅ Form navigation and workflow

## 📈 Comparison with WPF Version

| Feature | Windows Forms (This Version) | WPF Version |
|---------|------------------------------|-------------|
| **UI Framework** | Windows Forms | WPF (XAML) |
| **Data Storage** | CSV Files | SQL Server |
| **Projects** | 4 | 8 |
| **Testing** | Manual | MSTest Unit Tests (TDD) |
| **Architecture** | 3-tier | n-tier with DI |
| **Stored Procedures** | N/A | All data operations |
| **Mapping** | N/A | LocationIQ integration |
| **Themes** | Windows Standard | Custom themes |

## 🔄 Evolution to WPF Version

The lessons learned from this project informed the development of the WPF version:

### Improvements Made
1. **Database Migration**: CSV files → SQL Server for better data integrity
2. **UI Framework**: Windows Forms → WPF for more modern, flexible UI
3. **Testing**: Added comprehensive unit test suite with TDD approach
4. **Architecture**: Expanded to full n-tier with dependency injection
5. **Features**: Added mapping, advanced search, theme support
6. **Code Quality**: Implemented SOLID principles and interface-based design

### Skills Progression
- Basic file I/O → Database design and stored procedures
- Simple 3-tier → Full n-tier architecture with DI
- Manual testing → Test-Driven Development (TDD)
- Windows Forms → Modern WPF with XAML

## 📝 Academic Context

**Course**: .NET Development I  
**Semester**: Spring 2025  
**Focus**: Introduction to C# and Windows Forms development  
**Grade**: [Your grade if you want to include it]

This project met all course requirements:
- ✅ Multi-project solution
- ✅ Windows Forms UI
- ✅ File-based data storage
- ✅ CRUD operations
- ✅ User authentication
- ✅ Professional code organization

## 🎓 Portfolio Value

### Why This Version Matters

Including both versions in your portfolio demonstrates:

1. **Growth & Learning**: Shows progression from basics to advanced concepts
2. **Versatility**: Experience with multiple UI frameworks (WinForms & WPF)
3. **Data Management**: Understanding of different storage approaches (CSV & SQL)
4. **Architecture Evolution**: Journey from simple 3-tier to complex n-tier
5. **Problem-Solving**: Ability to refactor and improve based on experience

### For Employers

This repository showcases:
- ✅ Solid foundation in C# and .NET
- ✅ Understanding of Windows Forms development
- ✅ File I/O and data persistence
- ✅ Clean code organization
- ✅ Ability to learn and improve (see WPF version for progression)

## 🔗 Related Projects

**Next Version**: [Patriot Thanks - WPF Edition](https://github.com/DocBear71/PatriotThanks)
- Enhanced UI with WPF
- SQL Server database
- Unit testing with TDD
- Advanced features (mapping, themes, etc.)

## 📝 License

This project was developed as an academic project for .NET Development I coursework.

## 👤 Author

**Edward** - [LinkedIn](https://linkedin.com/in/yourprofile) | [Portfolio](https://yourportfolio.com)

## 🙏 Acknowledgments

- **Course Instructor**: For foundational .NET training
- **Patriot Thanks Platform**: Original inspiration from patriotthanks.com
- **Military Community**: For inspiring this meaningful project

---

**Note**: This is the original version of Patriot Thanks, showcasing fundamental .NET development skills. For the advanced implementation with modern architecture and database integration, see the [WPF version](https://github.com/DocBear71/PatriotThanks).

## 📚 Learning Path

If you're interested in following a similar progression:

1. **Start here**: Windows Forms + CSV files (this repository)
2. **Then advance to**: [WPF + SQL Server](https://github.com/DocBear71/PatriotThanks)
3. **Key concepts to learn**: XAML, SQL, TDD, dependency injection, SOLID principles

This progression mirrors a typical .NET learning journey from fundamentals to professional development practices.