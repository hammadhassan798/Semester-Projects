#include<iostream>
using namespace std;
float cheap(int n,string state);
main()
{
    string state;
    float result;
    int n;
    cout<<"Enter the number of kilometer : ";
    cin>>n;
    cout<<"Enter the period of the day (day/night) : ";
    cin>>state;
    result=cheap(n,state);
    cout<<"Lowest price for "<<n<<" kilometer : "<<result<<"  EUR"; 
}
float cheap(int n,string state)
{
    float finalprice;
    if(n>=100)
    {
        finalprice=n*(0.06);
    }
    if(n>=20 && n<100)
    {
        finalprice=n*(0.09);
    }
    if(n<20) 
    {
        if(state=="day")
        {
            finalprice=(n*0.79)+ 0.70;
        }
        else
        {
            finalprice=(n*0.90)+0.70;
        }
    }
    return finalprice;
}