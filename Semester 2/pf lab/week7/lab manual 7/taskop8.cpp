#include <iostream>
using namespace std;
int calculatemoney(int age, int price, int price2);
main()
{
    int age, price, price2, final;
    cout << "Enter the age : ";
    cin >> age;
    cout << "Enter the price of washing machine : ";
    cin >> price2;
    cout << "Enter the unit price of each toy : ";
    cin >> price;
    final = calculatemoney(age, price, price2);
    if (final >= 0)
    {
        cout << "Yes ,remaining money: " << final << endl;
    }
    else
    {
        cout << "No, need more money : " << -1 * final << endl;
    }
    return 0;
}
int calculatemoney(int age, int price, int price2)
{
    int toy = 0, money = 0, birthdaymoney = 0;
    for (int i = 1; i <= age; i++)
    {
        if (i % 2 == 0)
        {
            birthdaymoney += 10;
            money += (birthdaymoney - 1);
        }
        else
        {
            toy++;
        }
    }
    money = money + (toy * price);
    money = money - price2;
    return money;
}