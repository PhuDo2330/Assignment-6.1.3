using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6._1._3
{
    public class Double
    {
        public void DoubleZero(int[] nums)
        {
            // create the slow pointer 
            int left = 0;

            // loop 

            for (int right = 0; right < nums.Length; right++)
            {
                if (nums[right] != 0)
                {
                    // create a temporary holder 

                    int temp = nums[left];

                    // move the right number to the temp on the left 

                    nums[left] = nums[right];

                    // get the value we just strored to assign to the new " left\

                    nums[right] = temp;

                    // continue with the loop, keep increment  

                    left++;
                }




            }
        }
                            
            static void Main(string[] args)
            {
                Double dbl = new Double();

                int[] nums = { 0, 1, 0, 3, 12 };

                Console.WriteLine("input :");
                Console.WriteLine(string.Join(", ", nums));

                dbl.DoubleZero(nums);

                Console.WriteLine("output :");
                Console.WriteLine(string.Join(", ", nums));

            }









        


    }
}


// use two pointer to find the 0. Same direction two pointers 

// 