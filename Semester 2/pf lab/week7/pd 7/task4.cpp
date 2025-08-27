#include <iostream>
using namespace std;
void triangle(int num);
main()
{
    int num;
    cout << "Enter a nuber :";
    cin >> num;

    triangle(num);
}
void triangle(int num)
{
    int final;
    for (int i = 1; i <= num; i++)
    {
        final = (i * (i + 1) / 2); // formula for given sequence
    }
    cout << "Dots int triangle " << final << ",";
}