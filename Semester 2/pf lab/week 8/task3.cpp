#include <iostream>
using namespace std;
void plant(string, int, int, int);
main()
{
    string seed;
    int water, fert, temp; // taking input from user in main
    cout << "Enter seed type : ";
    cin >> seed;
    cout << "Enter units of water : ";
    cin >> water;
    cout << "Enter units of fertilizer : ";
    cin >> fert;
    cout << "Enter temperature : ";
    cin >> temp;
    plant(seed, water, fert, temp);
}
void plant(string seed, int water, int fert, int temp)
{
    if (temp >= 20 && temp <= 30) // check the temperature
    {
        for (int i = 1; i <= water; i++)
        {
            for (int k = 1; k <= water; k++) // increament according to the water
            {
                cout << "-";
            }
            for (int j = 0; j <= fert; j++) // for fertilizers
            {
                cout << seed;
            }
        }
    }
    else
    {
        for (int i = 1; i <= water; i++) // act notmally
        {
            for (int k = 1; k <= water; k++)
            {
                cout << "-";
            }
        }
        cout << seed;
    }
}