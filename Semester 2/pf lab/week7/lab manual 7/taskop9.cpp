#include <iostream>
using namespace std;
int calculatePrice(int money, int year);
main()
{
    int money, year, final;
    cout << "Enter Money : ";
    cin >> money;
    cout << "Enter year : ";
    cin >> year;
    final = calculatePrice(money, year);
    if (final >= 0)
    {
        cout << "Yes ! He will live a carefree life and will have " << final << "Dollars left . ";
    }
    else
    {
        cout << "He will need " << -1 * final << "dollars to survive ";
    }
}
int calculatePrice(int money, int year)
{
    int age = 18;
    int currentyear = 1800;
    for (; currentyear <= year; currentyear++)
    {
        if (currentyear % 2 == 0)
        {
            money -= 12000;
        }
        else
        {
            money -= 12000 + (50 * age);
        }
        age++;
    }
    return money;
}