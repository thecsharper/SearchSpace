
int[] nums = { 1, 3, 5, 7, 9 };
Console.WriteLine($"Is 5 in list? {Search(nums, 5)}"); // true
Console.WriteLine($"Is 4 in list? {Search(nums, 4)}"); // false
Console.WriteLine($"Is 10 in list? {Search(nums, 10)}"); // false

bool Search(int[] nums, int x)
{
    if (nums == null || nums.Length == 0) return false;

    int left = 0;
    int right = nums.Length - 1;

    while (left <= right)
    {
        // Approximate midpoint with addition
        int range = right - left;
        int mid = left;
        for (int i = 0; i < range / 2; i++) // Simulate halving with a loop
        {
            if (mid + 1 <= right) mid += 1;
        }

        if (mid > right) mid = right;

        if (nums[mid] == x)
            return true;
        else if (nums[mid] < x)
            left = mid + 1;
        else
            right = mid - 1;
    }

    return false;
}