# POO Challenge — Smartphones (C# OOP Demo)

This small console app demonstrates core **Object-Oriented Programming** (OOP) concepts in C# using a smartphone domain. You’ll see **abstraction**, **inheritance**, **encapsulation**, **polymorphism**, and **exception handling** in action.

---

## 🎯 Goals
- Model a `Smartphone` abstraction with common behavior.
- Create concrete smartphones (`Nokia`, `Iphone`) that specialize behavior.
- Validate state and handle errors with a custom exception.
- Practice constructor overloading and method overriding.

---

## 📁 Project Structure
```
poo-challenge/
├── Program.cs
├── Models/
│   ├── Smartphone.cs
│   ├── Nokia.cs
│   └── Iphone.cs
└── Exceptions/
    └── SmartphoneInvalidNumberException.cs
```

---

## 🧠 Key Concepts in This Codebase

### 1) Abstraction (what vs. how)
- `Smartphone` is an **abstract** class (cannot be instantiated) that defines the *what* every smartphone can do: `MakeCall`, `ReceiveCall`, and **abstract** `InstallApp`.
- Concrete classes (`Nokia`, `Iphone`) provide the *how* for `InstallApp`.

### 2) Inheritance (is-a)
- `Nokia : Smartphone` and `Iphone : Smartphone` reuse shared logic from the base class and add/override behavior where needed.

### 3) Encapsulation (hide internals)
- Internal fields `_model`, `_imei`, `_memory` are **readonly** and exposed via read-only properties `Model`, `IMEI`, `Memory`.
- Phone line is managed via the `Number` property (nullable string).

### 4) Polymorphism (many forms)
- `InstallApp` is `abstract` in `Smartphone` and has different outputs in `Nokia` and `Iphone`.
- In `Program.cs`, variables are typed as `Smartphone` but hold instances of `Nokia`/`Iphone` — calls dispatch to the correct override at runtime.

### 5) Exceptions (happy path + failure path)
- `SmartphoneInvalidNumberException` is thrown when attempting to call/receive without a valid `Number`:
  ```csharp
  if (string.IsNullOrEmpty(Number))
      throw new SmartphoneInvalidNumberException();
  ```
- The base class catches this exception and prints a user-friendly message.

---

## 🧩 Files Overview

### `Models/Smartphone.cs`
- Abstract base with common state/behavior:
  - Readonly fields and public getters for `Model`, `IMEI`, `Memory`.
  - Overloaded constructors:
    - `(model, imei, memory)`
    - `(model, imei, memory, number)`
  - Validation in `MakeCall()` and `ReceiveCall()`; throws `SmartphoneInvalidNumberException` when `Number` is null/empty.
  - `public abstract void InstallApp(string name);`

### `Models/Nokia.cs` & `Models/Iphone.cs`
- Concrete types that **forward constructor args to the base** and **override** `InstallApp` to print model-specific install messages.

### `Exceptions/SmartphoneInvalidNumberException.cs`
- Custom exception that surfaces a friendly error when calls are attempted without a number.

> **Note:** The message currently reads: `"Needs a valid number to  or receive a call..."`. Consider fixing the typo to: `"Needs a valid number to make or receive a call..."`.

---

## ▶️ How to Run

**Requirements:** .NET SDK 9

From the project root:
```bash
dotnet build
 dotnet run
```

If you changed namespaces or folder names, ensure your `using` directives match.

---

## 🖥️ What `Program.cs` Does
1. Creates a **Nokia** with a valid number and exercises:
   - Reads properties (`Model`, `IMEI`, `Memory`, `Number`)
   - Installs an app
   - Makes and receives a call successfully
2. Creates an **Iphone** **without** a number and exercises:
   - Reads properties (note: `Number` prints empty)
   - Installs an app
   - Attempts to call/receive → triggers the custom exception and prints its message
3. Assigns a number to the iPhone and tries again → success.

---

## 🧪 Example Output (trimmed)
```
============ NOKIA TEST ============
Nokia MODEL: Big Brick
Nokia IMEI: 123456
Nokia MEMORY: 16
Iphone NUMBER: 555-123-456
Installing app "Shopee" on Nokia
Number 555-123-456 is making a call...
Number 555-123-456 is receiving a call...

============ IPHONE TEST ============
Iphone MODEL: Big Brick
Iphone IMEI: 654321
Iphone MEMORY: 32
Iphone NUMBER:
Installing app "Temu" on Iphone
Needs a valid number to  or receive a call...
Needs a valid number to  or receive a call...
Adding 555-321-654 to Iphone...
Number 555-321-654 is making a call...
Number 555-321-654 is receiving a call...
```
> The `Iphone NUMBER:` line under the Nokia section is just a label typo in `Program.cs`. Functionally it prints the Nokia number.

---

## 🧾 License
Use freely for learning and teaching. No warranty.
