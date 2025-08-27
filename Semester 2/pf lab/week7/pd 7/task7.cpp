#include <iostream>
using namespace std;
string hirement(int day, int treated, int untreated); // prototype
main()
{
    int day, treated = 0, untreated = 0;
    string result;
    cout << "Enter number of days you visited hospital : ";
    cin >> day;
    result = hirement(day, treated, untreated);
    cout << result;
}
string hirement(int day, int treated, int untreated)
{
    int total = 0;
    int patients = 0;
    treated = 0;
    untreated = 0;
    int doctors = 7;
    for (int i = 1; i <= day; i++)

    {
        cout << "Number of pateint who visited on Day" << i << " :";
        cin >> patients;
        total += patients;
        if (i % 3 == 0 && untreated > treated)
        {
            doctors++;
        }
        if (patients > doctors)
        {
            treated += doctors;
            untreated += patients - doctors; // subtracting remaining patients
        }
        else
        {
            treated += patients;
        }
    }
    return "Treated : " + to_string(treated) + "\n" + "untreated :" + to_string(untreated);
}