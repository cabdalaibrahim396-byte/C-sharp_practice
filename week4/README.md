Chapter 4: Loops, Files, and Random Numbers
1. The while Loop
- A while loop repeats a statement or group of statements as long as a condition is true.
- It uses a Boolean expression that can be true or false.
- The statements inside the loop are called the loop body.
- Each repetition is called an iteration.
- A counter variable is used to track how many times a loop runs.
- A while loop is a pretest loop because it checks the condition before execution.
- If the condition is false at the beginning, the loop will not execute.
2. Infinite Loops
- An infinite loop is a loop that never stops.
- It happens when the condition always remains true.
- One common reason is forgetting to update the counter variable.
- An infinite loop continues until the program is interrupted.
3. Increment and Decrement Operators
- Increment means increasing a variable's value by one.
- Decrement means decreasing a variable's value by one.
- C# provides two operators: increment and decrement.
Postfix Mode:
- The operator is placed after the variable.
- It uses the old value first, then changes the value.
Prefix Mode:
- The operator is placed before the variable.
- It changes the value first, then uses the new value.
4. The for Loop
- A for loop is designed for situations where a counter controls the number of repetitions.
- It has three important parts:
1. Initialization: Defines the starting value of the counter.
2. Test: Checks whether the condition is true or false.
3. Update: Increases or decreases the counter.
- A for loop is a pretest loop.
- It can count forward or backward.
5. The do-while Loop
- A do-while loop executes its statements before checking the condition.
- It is called a posttest loop.
- The statements execute at least once, even if the condition is false.
- It is different from the while loop because it checks the condition after execution.
6. Using Files for Data Storage
Files allow programs to save information for later use.

There are three main steps:
1. Open the file: Connect the file to the program.
2. Process the file: Read or write information.
3. Close the file: Disconnect the file from the program.
Types of files:
- Text File: Contains data encoded as text and can be viewed using a text editor.
- Binary File: Contains data that has not been converted into text and cannot normally be viewed using a text editor.
This chapter focuses on text files.
7. File Accessing
A file object is an object associated with a specific file that allows a program to work with it.

There are two important classes:
- StreamWriter: Used to write information into a text file.
- StreamReader: Used to read information from a text file.
Writing data to a file:
- Create a StreamWriter object.
- Open the file.
- Write information into the file.
- Close the file.
Reading data from a file:
- Create a StreamReader object.
- Open the file.
- Read the information.
- Close the file.
Important methods:
- Write: Writes information without creating a new line.
- WriteLine: Writes information and moves to a new line.
- ReadLine: Reads one line of information.
- Read: Reads characters.
- ReadToEnd: Reads all remaining information.
8. CreateText vs AppendText
- CreateText: Creates a text file. If the file already exists, its old contents are erased.
- AppendText: Adds new information to an existing file without deleting its old contents.
9. Reading a File with a Loop
- A file may contain many lines of information.
- A loop can be used to read all the lines.
- EndOfStream is a Boolean property.
- It indicates whether the end of a file has been reached.
- It helps the program know when to stop reading.
10. OpenFileDialog and SaveFileDialog
These controls allow users to open and save files using standard Windows dialog boxes.

OpenFileDialog:
- Displays an Open dialog box.
- Allows users to select a file.
SaveFileDialog:
- Displays a Save As dialog box.
- Allows users to select where to save a file.
DialogResult:
- OK means the user confirms the selection.
- Cancel means the user cancels the operation.
Two important properties:
- FileName: Stores the selected file's path and name.
- InitialDirectory: Specifies the folder that appears first.
11. Random Numbers
- C# provides the Random class to generate random numbers.
- Random numbers can be integers or decimal numbers.
Two important methods:
- Next: Generates a random integer.
- NextDouble: Generates a decimal number from 0.0 to less than 1.0.
The Random class can also generate numbers within a specified range.
12. The Load Event
- The Load event occurs when an application form is loaded into memory.
- It allows the programmer to execute instructions when the form starts.
- The Load event handler can be created by double-clicking the form in the Designer.
- Any instructions inside the Load event execute when the form is launched.

Important definitions to memorize
Term	Definition
while loop	Repeats while a condition is true
Infinite loop	A loop that never stops
Increment	Increases a value by one
Decrement	Decreases a value by one
for loop	Repeats instructions using a counter
do-while	Executes before checking the condition
Text file	Stores data as text
Binary file	Stores data in binary format
StreamWriter	Writes data to a file
StreamReader	Reads data from a file
Random	Generates random numbers
Load Event	Occurs when a form loads