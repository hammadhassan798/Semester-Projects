#include <iostream>
#include <iomanip>
using namespace std;
float cargo(int count);
main()
{
    int count;
    float result;
    cout << "Enter the count for transportation : ";
    cin >> count;
    result = cargo(count);
    cout << fixed << setprecision(2) << result;
}
float cargo(int count)
{
    float size;
    float price = 0.0; // declaring variable for sepereately
    float average = 0.0;
    float miniperc = 0.0, truckperc = 0.0, trainperc = 0.0;
    float totalsize = 0.0;
    int minibustons = 0, trucktons = 0, train = 0;
    for (int i = 1; i <= count; i++)
    {
        cout << "Enter the tonnage of cargo " << i << " : ";
        cin >> size;
        totalsize += size;
        if (size <= 3)
        {
            price += 200 * size;
            minibustons += size;
        }
        else if (size > 3 && size <= 11)
        {
            price += 175 * size;
            trucktons += size;
        }
        else if (size > 11)
        {
            price += 120 * size;
            train += size;
        }

        miniperc = (minibustons / totalsize) * (100.0);
        truckperc = (trucktons / totalsize) * (100.0);
        trainperc = (train / totalsize) * (100.0);
    }
    for (int i = 1; i <= count; i++)
        if (totalsize > 0)
        {
            average = price / totalsize;
        }
    cout << fixed << setprecision(2) << miniperc << " %" << endl; // calculating percenages
    cout << fixed << setprecision(2) << truckperc << " %" << endl;
    cout << fixed << setprecision(2) << trainperc << " % " << endl;
    return average;
}