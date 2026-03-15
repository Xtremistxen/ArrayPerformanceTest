using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace ArrayPerformanceTest
{
    public partial class ArrayTest : Form
    {
        public ArrayTest()
        {
            InitializeComponent();
        }
        // Click the button to run the test
        private void btnRunTest_Click(object sender, EventArgs e)
        {
            // Converts the text from the textbox into a interger value
            try
            {
                // Convert user input to integer
                int size = int.Parse(txtArraySize.Text);

                // Checks that the number follows the rules if number is greater than 0
                // Or less than 100000
                if (size <= 0 || size >= 100000)
                {
                    MessageBox.Show("Please enter a number must be greater than 0 and less than 100,000.");
                    return;
                }

                // Create the integer array using the size eneter by the user
                int[] numbers = new int[size];

                // Creates a random object to generate random numbers
                Random random = new Random();

                // Creates a stopwatch object to measure the performance numbers
                Stopwatch stopwatch = new Stopwatch();

                
                // Time array generation
                
                stopwatch.Start();

                // Fill the array with random integers
                for (int i = 0; i < numbers.Length; i++)
                {
                    numbers[i] = random.Next(1, 1000000);
                }

                // Stops timing after the array has been filled
                stopwatch.Stop();

                // Save timing how long it takes to generate and store random numbers
                long generateTime = stopwatch.ElapsedMilliseconds;

                // Reset stopwatch before sorting
                stopwatch.Reset();

                
                // Time array sorting
                stopwatch.Start();

                // Sorts the array in escending order
                Array.Sort(numbers);

                // Stop timing after the sort is completed 
                stopwatch.Stop();

                // Save the time it took to sort the array in milliseconds
                long sortTime = stopwatch.ElapsedMilliseconds;

                // Display results on the form
                lblGenerateTime.Text = "Generate Time: " + generateTime + " ms";
                lblSortTime.Text = "Sort Time: " + sortTime + " ms";
            }
            catch (Exception)
            {
                // This exception catches nonnumber input by the user and shows an error message instead of crashing
                MessageBox.Show("Please enter numbers only.");
            }
        }
    }
}