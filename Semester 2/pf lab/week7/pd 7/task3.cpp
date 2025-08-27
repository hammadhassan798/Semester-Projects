#include <iostream>
using namespace std;
void amplitude(int num); // prototype
main()
{
    int num;
    cout << "Enter  the number to apmplify: ";
    cin >> num;
    amplitude(num);
}
void amplitude(int num) // function definitionn
{
    for (int i = 1; i <= num; i++)
    {
        if (i % 4 == 0)
        {
            int n = i * 10;
            cout << n << ",";
        }
        else
        {
            cout << i << ",";
        }
    }
}