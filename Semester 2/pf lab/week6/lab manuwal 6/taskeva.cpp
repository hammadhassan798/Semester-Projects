#include <iostream>
using namespace std;

void fibonn(long limit)
{
    int a1 = 0, b2 = 1, next;
    int mult = 1;

    cout << "Fibonacci Series up to " << limit << ": ";
    
    
    if (a1 <= limit)
    {
    cout << a1 << " ";
    } 
    if (b2 <= limit) {
        cout << b2 << " ";
        mult *= b2;  
    }

    next = a1 + b2;
    while (next < limit)
    {
        cout << next << " ";
        mult *= next;  
        a1 = b2;
        b2 = next;
        next = a1 + b2;
    }
    cout << endl;

    cout << "Product of Fibonacci terms up to " << limit << ": " << mult << endl;
}

int main()
{
    long  limit;
    cout << "Enter the limit for Fibonacci sequence: ";
    cin >> limit;
    fibonn(limit);
    return 0;
}
