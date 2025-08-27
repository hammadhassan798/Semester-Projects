#include <iostream>
using namespace std;
int factorial(int a);
main()
{
    int number;
    cout<<"Enter a number : ";
    cin>>number;
    int fac=factorial(number);
    cout<<fac;
}
int factorial(int a)
{
    int fac = 1;
    if (a > 0)
    {
        for (int i = 1; i <= a; i++)
        {
            fac *= i;
        }
    }
    return fac;
}