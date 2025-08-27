#include <iostream>
using namespace std;
void printupper(); // prototyes
void printlower();
main()
{
    printupper();
    printlower();
}
void printlower()
{
    for (int i = 16; i >= 1; i--) // for rows
    {
        for (int y = 1; y <= (16 - i); y++) // for spaces
        {
            cout << "  ";
        }
        for (int n = 1; n <= i; n++) // for charcter
        {
            cout << "* ";
        }

        cout << endl;
    }
}
void printupper()
{
    for (int i = 1; i <= 16; i++) // for rows
    {
        for (int y = 1; y <= 16 - i; y++) // for space
        {
            cout << "  ";
        }
        for (int n = 1; n <= i; n++) // for character
        {
            cout << "* ";
        }
        cout << endl;
    }
}