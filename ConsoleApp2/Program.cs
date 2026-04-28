using System;
//Question 1
namespace StudentResultsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Let's start by setting up a place to store the student's name.
            // We write a message to the screen asking for it.
            Console.Write("Enter student name: ");

            // Then, we read whatever the user types on the keyboard and save it in a word variable (a string).
            string studentName = Console.ReadLine();

            // Now we need the marks for three subjects. 
            // To keep things from getting messy, I'm using a separate chunk of code (a method) below called 'GetValidMark'.
            // Think of it as a helpful assistant that won't take 'no' or gibberish for an answer!
            double mark1 = GetValidMark("Enter mark for Subject 1: ");
            double mark2 = GetValidMark("Enter mark for Subject 2: ");
            double mark3 = GetValidMark("Enter mark for Subject 3: ");

            // Time to crunch the numbers. First, we add all three marks together.
            double totalMarks = mark1 + mark2 + mark3;

            // Next, we calculate the average by taking that total and dividing it by 3.
            double averageMarks = totalMarks / 3;

            // We need a way to store whether they passed or failed as text.
            string resultStatus;

            // Let's use simple logic that reads easily: if the average is exactly 50 or anything higher, they pass.
            if (averageMarks >= 50)
            {
                resultStatus = "PASS";
            }
            // If it's anything less than 50, unfortunately, they fail.
            else
            {
                resultStatus = "FAIL";
            }

            // We need to capture the exact moment this result is being generated.
            // We ask the computer for 'DateTime.Now', then format it strictly to match your example: Day Month Year Hours:Minutes:Seconds.
            string issueDate = DateTime.Now.ToString("dd MMM yyyy HH:mm:ss");

            // Printing an empty line just gives our console window some breathing room.
            Console.WriteLine();

            // Now we build the final report, line by line, exactly how your assignment asked for it.
            Console.WriteLine("===== STUDENT RESULTS =====");

            // The dollar sign ($) lets us plug our variables directly into the sentence easily.
            Console.WriteLine($"Student Name: {studentName}");
            Console.WriteLine($"Total Marks: {totalMarks}");

            // For the average, we only want one decimal place (like 93.7). The ':F1' does that trick for us!
            Console.WriteLine($"Average Marks: {averageMarks:F1}");

            Console.WriteLine($"Result: {resultStatus}");
            Console.WriteLine($"Result Issued At: {issueDate}");

            // One last blank line so the final message isn't squished against the results.
            Console.WriteLine();

            // We ask the user to press a key so the window stays open until they are ready to close it.
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        // Here is that helpful assistant method we talked about earlier.
        // You give it a question to ask (the prompt), and it promises to return a valid decimal number (a double).
        static double GetValidMark(string prompt)
        {
            // We create an empty box to hold our valid mark once we finally get it.
            double validMark;

            // We are going to trap the user in this loop until they give us a proper number.
            // 'while (true)' means this will loop forever until we explicitly tell it to stop.
            while (true)
            {
                // Ask the question (like "Enter mark for Subject 1: ")
                Console.Write(prompt);

                // Read what they typed.
                string input = Console.ReadLine();

                // Here is the magic part. 'TryParse' tries to convert their text into our 'double' number box.
                // If it works perfectly, it gives us a 'true' signal.
                if (double.TryParse(input, out validMark))
                {
                    break;
                }
                // If TryParse fails (maybe they typed letters instead of a number), it gives us 'false'.
                else
                {
                    // We let them know what went wrong nicely and let the loop run again from the top.
                    Console.WriteLine("Oops! That doesn't look like a valid numeric mark. Please try again.");
                }
            }

            // Finally, hand the valid, error-free mark back to the main program so it can do the math.
            return validMark;
        }
    }
}