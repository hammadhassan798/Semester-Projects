#include <iostream>
using namespace std;
int frequencyChecker(int num, int digit);
main()
{
    int num;
    int digit;
    int final;
    cout << "Enter a number : ";
    cin >> num;
    cout << "Enter the digit toc check : ";
    cin >> digit;
    final = frequencyChecker(num, digit);
    cout << "Frequency : " << final;
}
int frequencyChecker(int num, int digit)
{
    int digi = 0;
    int freq = 0;
    while (num != 0)
    {
        freq = num % 10;
        freq = num / 10;
        if (freq == digit)
        {
            digi = digi + 1;
        }
    }
    return digi;
}