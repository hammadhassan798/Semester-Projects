#include <iostream>
using namespace std;
string prime(int n);
int total(int orig);
main()
{
    int num;
    cout << "Enter a number : ";
    cin >> num;
    int result = total(num);
    cout << result;
    
}
string prime(int n)
{
    int d = 0;
    string state;
    for (int i = 1; i <= n; i++)
     {   if (n % i == 0)
        {
            d++;
        }
     }
    if (d == 2)
    {
        state = "true";
    }
    else
    {
        state = "false";
    }
    return state;
}
int total(int orig)
{
    int count = 0;
    string result;
    int i;
    for (i = 1; i <= orig; i++)
    {
        result = prime(i);
        if (result == "true")
        {
            count = count + 1;
        }
    }
    return count;
}
