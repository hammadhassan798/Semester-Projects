#include <iostream>
using namespace std;
main()
{
    int n;
    cout << "Enter the length of the array : ";
    cin >> n;
    char reverse[n];
    cout << "Enter the word : ";
    for (int i = 1; i < n; i++)
    {
        cin >> reverse[i];
    }

    for (int i = n; i >=0; i--)
    {
        cout << reverse[i]<<endl;
    }
}