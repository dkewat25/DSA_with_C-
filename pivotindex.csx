using System;

int[] nums = { 1, 7, 3, 6, 5, 6 };

int result = PivotIndex(nums);

Console.WriteLine(result);

 int PivotIndex(int[] nums)
{
    // Write your logic here
        // int[] prefix= new int [nums.Length];
        // int pivot;
        // int leftsum=0;
        // int rightsum=0;
        // prefix[0]=nums[0];
        // for(int i=1;i<nums.Length;i++){
        //     prefix[i]=prefix[i-1]+nums[i];
        // }
        
        int total=0;
        int leftsum=0;
        int rightsum=0;
        for(int i = 0; i < nums.Length; i++)
    {
        total=total+nums[i];
    }
        Console.WriteLine("\nTotal"+total);


//int[] nums = { 1, 7, 3, 6, 5, 6 };

        for(int i = 0; i < nums.Length; i++)
    {
        
            leftsum=0;
            for(int j = 0; j < i; j++)
            {
                leftsum=leftsum+nums[j];
            }
        

        rightsum=total-leftsum-nums[i];
        Console.WriteLine($"Left Sum: {leftsum} , Right Sum{rightsum} , nums[i]={nums[i]} ");
        if (rightsum == leftsum)
        {
            Console.WriteLine("Got the pivot index"+i);
            return i;
        }
    }
    // leftsum+nums[i]+rightsum=total;

        // for (int i=0;i<nums.Length-1;i++){
        //     for(int j=1;j<nums.Length;j++){
        //         sumrange(i,j);
        //     }
        // }


    return -1;
}