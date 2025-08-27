#include <iostream>
using namespace std;
int findlargest(int arr[], int size)
{
    int max=0;
    arr[size];
    for(int i=0;i<size;i++)
    {
        if(arr[i]>max)
        {
            max=arr[i];
        }
    }
    return max;
}
main()
{
    int size;
    int arra[size];
     cout << "Enter the number of elements : ";
    cin >> size;
    for (int i = 0; i < size; i++)
    {
        int res = findlargest(arra, size);
        cout<<res;
    }
}