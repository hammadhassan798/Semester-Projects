#include <iostream>
using namespace std;
void print();
main()
{
    print();
}
void print()
{
    for (int i = 15; i >= 1; i--) // loop execute for 15 times
    {
        for (int n = 1; n <= i; n++) // inner loop execute according to outer loop
        {
            cout << "*";
        }
        cout << endl;
    }
}