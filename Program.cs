//*****************************************************************************
//** 1262. Greatest Sum Divisible by Three                          leetcode **
//*****************************************************************************
//** Numbers gather, summed in threes,                                       **
//** A dance of remainders on algorithmic breeze.                            **
//** Drop the smallest strays so harmony stays,                              **
//** And the greatest divisible sum forever stays.                           **
//*****************************************************************************

int maxSumDivThree(int* nums, int numsSize) {
    int sum = 0;

    int min1 = 1000000000;
    int min11 = 1000000000;
    int min2 = 1000000000;
    int min22 = 1000000000;

    for(int i = 0; i < numsSize; i++)
    {
        int x = nums[i];
        sum += x;
        int r = x % 3;

        if(r == 1)
        {
            if(x < min1)
            {
                min11 = min1;
                min1 = x;
            }
            else if(x < min11) min11 = x;
        }
        else if(r == 2)
        {
            if(x < min2)
            {
                min22 = min2;
                min2 = x;
            }
            else if(x < min22) min22 = x;
        }
    }

    int rem = sum % 3;

    if(rem == 0)
    {
        return sum;
    }

    int remove1, remove2, remove, retval;

    if(rem == 1)
    {
        remove1 = min1;
        remove2 = (min2 == 1000000000 || min22 == 1000000000)
                    ? 1000000000 : min2 + min22;
        remove = remove1 < remove2 ? remove1 : remove2;
        retval = (remove == 1000000000) ? 0 : sum - remove;
    }
    else
    {
        remove1 = min2;
        remove2 = (min1 == 1000000000 || min11 == 1000000000)
                    ? 1000000000 : min1 + min11;
        remove = remove1 < remove2 ? remove1 : remove2;
        retval = (remove == 1000000000) ? 0 : sum - remove;
    }

    return retval;
}