#include <iostream>
using namespace std;
string howbad(int number);
bool isPrime(int a);
main()
{
    int num;
    string comment;

    cout << "Enter a number : ";
    cin >> num;
    comment = howbad(num);
    cout << comment;
}
string howbad(int number)
{
    string result;
    int binary = 0;
    int n;
    while (number != 0)
    {
        n = number % 2; // takking mode to check binary
        binary += n;    // adding to binary
        number /= 2;    // remove last
    }
    if (binary % 2 == 0)
    {
        result = "Evil";
    }
    else if (binary % 2 != 0)
    {
        result = "Oddish ";
    }
    if (isPrime(binary))
    {
        result = result + "Pernicious";
    }
    return result;
}
bool isPrime(int a)
{
    int count = 0;
    for (int i = 1; i <= a; i++)
    {
        if (a % i == 0)
        {
            count++;
        }
    }
    if (count == 2)
    {
        return true;
    }
}