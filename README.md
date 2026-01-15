# Programming 3 – Lab 2  
String Manipulation and Object-Oriented Programming in C#

## Overview

This project corresponds to Laboratory 2 of the Programming 3 course at Jala University.  
The objective of this laboratory is to reinforce Object-Oriented Programming (OOP) concepts in C# through the implementation of classes that encapsulate and manipulate string data.

The solution demonstrates the use of properties, fields, methods, constructors, destructors, access modifiers, and string manipulation techniques following C# coding conventions.

Repository URL:  
https://gitlab.com/jala-university1/cohort-5/ES.CSPR-231.GA.T1.26.M1/SD/labs/lab2/botina.alejandro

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
├── Models/
│   └── ManagedString.cs
└── Services/
└── StringProcessor.cs

```

---

## Description of the Implementation

### ManagedString Class

The `ManagedString` class represents a string entity and encapsulates its value.  
It includes:

- A private field to store the string value
- A public property to control access
- A constructor to initialize the object
- A destructor included for academic purposes
- Basic string-related methods such as length calculation and conversion to uppercase

This class demonstrates proper encapsulation and controlled access to data.

---

### StringProcessor Class

The `StringProcessor` class uses an instance of `ManagedString` to perform additional string operations.  
It provides methods to:

- Split a string into a character array and join it back into a string
- Extract substrings from a given string
- Compare strings using case-insensitive comparison
- Search for substrings within a string

This class demonstrates separation of responsibilities and reuse of existing classes.

---

### Program Execution

The `Program.cs` file acts as the entry point of the application.  
It interacts with the user through the console, instantiates the classes, and demonstrates all required functionalities using user-provided input.

---

## Object-Oriented Programming Principles Applied

### Encapsulation

Encapsulation is applied by defining private fields within the `ManagedString` class and exposing controlled access through public properties and methods. This prevents direct modification of internal data.

### Abstraction

Abstraction is achieved by providing only relevant operations through public methods while hiding internal implementation details from the user of the class.

### Inheritance

While inheritance is not directly implemented in this laboratory, the design allows for future extension where `ManagedString` could be inherited by specialized string classes.

### Polymorphism

Polymorphism is conceptually supported through method design and could be applied by overriding string-related behaviors in derived classes if inheritance were introduced.

---

## How to Run the Project

From the root directory of the repository, execute:

```

dotnet run --project src/Programming3.Lab2.App

```

Ensure that the .NET 9.0 SDK is installed and selected using the provided `global.json` file.

---

## License

This project is licensed under the MIT License.  
Copyright © 2026 CodeWithBotinaOficial
