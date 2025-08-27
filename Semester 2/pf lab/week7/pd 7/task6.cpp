#include <iostream>
using namespace std;
bool isprime(int n);
void primorial(int num);
int main()
{
    int num;
    cout << "Enter number : ";
    cin >> num;
    primorial(num);
    return 0;
}
bool isprime(int n)
{
    int d = 0;
    bool state = false;
    for (int i = 1; i <= n; i++) // check for prime
    {
        if (n % i == 0)
        {
            d++;
        }
    }
    if (d == 2)
    {
        state = true;
    }
    else
    {
        state = false;
    }
    return state;
}
void primorial(int num)
{
    int total = 1;
    int n = 2;
    for (int i = 0; i <= num; i++)
    {
        if (isprime(n)) // check prime
        {
            total = total * n; // multiplied them
        }
        n++;
    }
    cout << total;
}
