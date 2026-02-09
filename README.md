# Arithmetic Grammar & Lexical Analyzer

This project is a specialized C# tool designed to perform lexical analysis on arithmetic expressions. It determines whether a given input string adheres to the formal rules of a defined arithmetic grammar.

###  Theoretical Background
The analyzer evaluates strings based on a set of lexical rules (Tokens):
* **Identifiers:** Consist of letters (e.g., `a`, `var`).
* **Numbers:** Consist of digits.
* **Operations:** Standard operators (`+`, `-`, `*`, `/`).

**Grammar Rules Validated:**
1. Expressions must not start with an operator.
2. Identifiers cannot immediately follow numbers (and vice versa) without an operator.
3. Double operators (e.g., `++`) are strictly prohibited.
4. Expressions must not end with an operator.

This laboratory work was completed during the 2nd year of study at **Lviv Polytechnic National University**.

###  Key Features
* **State-Based Lexical Scanning:** Uses an enumeration-based approach (`TokenType`) to track and validate the sequence of characters.
* **Dual Input Support:** Analyze strings entered manually via the console or loaded directly from text files.
* **Dynamic Animations:** Features a unique ASCII-art intro and a festive holiday-themed ending (Christmas tree and snowman) built using `System.Threading` and cursor positioning.
* **Robust Error Reporting:** Provides exact position tracking for syntax errors (e.g., "Error at pos 5: Double operation").
* **Multi-encoding Support:** Fully compatible with `UTF-8` and `Unicode` for diverse character handling.

###  Technical Stack
* **Language:** C# (.NET)
* **Concepts:** Lexical analysis, Finite State Machine (FSM) logic, File I/O, Console UI/UX.

###  How to Use
1. Run the console application.
2. Watch the dynamic intro animation.
3. Choose to enter an expression manually or provide a file path.
4. Review the validation results (Success/Failure) and continue analyzing or exit to see the holiday ending.
