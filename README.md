# Programming 3 – Lab 2  
Media Catalog Console Application in C#

## Overview

This project corresponds to Laboratory 2 of the Programming 3 course at Jala University.  
The main objective of this laboratory is to apply Object-Oriented Programming (OOP) principles in C# through the development of a console application that manages a catalog of favorite movies and TV series.

The application allows the user to interact with the system using a cyclic menu that implements basic CRUD operations: Add, Show, Edit, and Remove catalog items.

Repository URL:   
https://gitlab.com/jala-university1/cohort-5/ES.CSPR-231.GA.T1.26.M1/SD/labs/lab2/botina.alejandro.git

---

## Technologies Used

- .NET SDK 9.0  
- C#  
- GitLab  
- Rider IDE  

---

## Project Structure

```
Programming3.Lab2/
│
├── Programming3.Lab2.sln
├── global.json
├── .gitignore
├── LICENSE
│
└── src/
    └── Programming3.Lab2.App/
    ├── Program.cs
    └── Models/
        ├── MediaItem.cs
        ├── Movie.cs
        └── Series.cs
```

---

## Application Description

The system is a console-based application that allows the user to manage a media catalog.  
The following operations are available through an interactive menu:

- **Add:** Register a new movie or series in the catalog.
- **Show:** Display all registered items.
- **Edit:** Modify the title of an existing catalog item.
- **Remove:** Delete a specific item from the catalog.
- **Exit:** Terminate the application.

All operations are performed during runtime using in-memory data structures.

---

## Object-Oriented Design

### MediaItem (Base Class)

The `MediaItem` class represents a generic catalog item and serves as the base class for all media types.  
It defines common attributes such as title and release year, and declares an abstract method to display item information.

This class demonstrates **abstraction** and **encapsulation** by exposing only the necessary behavior to derived classes.

---

### Movie Class

The `Movie` class inherits from `MediaItem` and represents a movie entity.  
It extends the base class by adding a specific attribute for movie duration and overrides the method responsible for displaying information.

---

### Series Class

The `Series` class also inherits from `MediaItem` and represents a television series.  
It introduces an attribute for the number of seasons and provides its own implementation of the display method.

---

## Object-Oriented Programming Principles Applied

### Encapsulation

Encapsulation is achieved by controlling access to class attributes through access modifiers and public methods.  
This prevents direct manipulation of internal state and ensures data integrity.

### Abstraction

Abstraction is implemented through the use of an abstract base class (`MediaItem`), which defines common behavior while allowing derived classes to provide specific implementations.

### Inheritance

Inheritance is demonstrated by the `Movie` and `Series` classes extending the `MediaItem` base class, promoting code reuse and logical hierarchy.

### Polymorphism

Polymorphism is applied by overriding the `DisplayInfo` method in each derived class, allowing different behaviors to be executed through a common base type reference.

---

## How to Run the Application

From the root directory of the repository, execute the following command:

```

dotnet run --project src/Programming3.Lab2.App

```

Make sure the .NET 9.0 SDK is installed and selected using the provided `global.json` file.

---

## License

This project is licensed under the MIT License.  
Copyright © 2026 CodeWithBotinaOficial
