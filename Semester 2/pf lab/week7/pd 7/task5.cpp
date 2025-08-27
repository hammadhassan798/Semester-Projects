#include <iostream>
using namespace std;
void prime(int num); // prototype
main()
{
    int num;
    cout << "Enter a number: ";
    cin >> num;
    prime(num);
}
void prime(int num)
{
    int d = 0;
    for (int i = 1; i <= num; i++)
    {
        if (num % i == 0)
        {
            d++;
        }
    }
    if (d == 2) // because prime has only two factors
    {
        cout << "1";
    }
    else
    {
        cout << "0";
    }
}