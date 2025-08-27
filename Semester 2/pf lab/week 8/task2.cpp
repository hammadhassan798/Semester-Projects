#include <iostream>
using namespace std;
int calculatedamage(string, string, int, int);
main()
{
    string yourtype, opponenttype;
    int yourattack, opponentdefence;
    cout << "Enter your type : ";
    cin >> yourtype;
    cout << "Enter your opponenttype : ";
    cin >> opponenttype;
    cout << "Enter you attack: ";
    cin >> yourattack;
    cout << "Enter your opponent defence : ";
    cin >> opponentdefence;
    int result = calculatedamage(yourtype, opponenttype, yourattack, opponentdefence);
    cout << result;
}
int calculatedamage(string yourtype, string opponenttype, int yourattackpower, int opponentdefence)
{
    float damage = 0, effectiveness;
    if ((yourtype == "fire") && (opponenttype == "grass"))
    {

        effectiveness = 2;
    }
    if ((yourtype == "fire") && (opponenttype == "water"))
    {

        effectiveness = (0.5);
    }
    if ((yourtype == "fire") && (opponenttype == "electric"))
    {

        effectiveness = 1;
    }
    if ((yourtype == "water") && (opponenttype == "grass"))
    {
        effectiveness = (0.5);
    }
    if ((yourtype == "water") && (opponenttype == "electric"))
    {

        effectiveness = (0.5);
    }
    if ((yourtype == "grass") && (opponenttype == "electric"))
    {

        effectiveness = 1;
    }
    damage = 50 * (yourattackpower / opponentdefence) * effectiveness;
    return damage;
}