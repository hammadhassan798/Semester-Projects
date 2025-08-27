#include <iostream>
using namespace std;
void fibonn(int num);
int main()
{
    long n;
    cout << "Enter the number of terms: ";
    cin >> n;

    if (n <= 0)
    {
        cout << "Please enter a positive integer.";
    }
    else if (n == 1)
    {
        cout << "Fibonacci Series: 0";
    }
    else
    {
        fibonn(n);
    }

    return 0;
}

#include <iostream>
using namespace std;

void fibonn(int num)
{
    int a1 = 0, b2 = 1, next;
    int mult = 1;

    cout << "Fibonacci Series: " << a1 << " " << b2 << " ";

    for (int i = 2; i < num; i++)
    {
        next = a1 + b2;
        cout << next << " ";
        a1 = b2;
        b2 = next;
    }
    cout << endl;

  
    a1 = 1;
    b2 = 1;
    mult = a1 * b2; 

    for (int i = 2; i < num; i++)
    {
        next = a1 + b2;
        mult *= next;
        a1 = b2;
        b2 = next;
    }

    cout << "Product of Fibonacci Series: " << mult << endl;
}

