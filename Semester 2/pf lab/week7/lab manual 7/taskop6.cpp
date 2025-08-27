#include<iostream>
using namespace std;
int calculateLCM(int n1,int n2,int gcd);
int calculateGCD(int n1,int n2);
main()
{
    int num1,num2,gcd,lcm;
    cout<<"Enter first number : ";
    cin>>num1;
    cout<<"Enter seond number : ";
    cin>>num2;
    gcd=calculateGCD(num1,num2);
    lcm=calculateLCM(num1,num2,gcd);
    cout<<"LCM: "<<lcm<<endl;
    cout<<"GCD : "<<gcd;
}
int calculateGCD(int n1,int n2)
{
    int rem;
    while (n2!=0)
    {
        rem=n1%n2;
        n1=n2;
        n2=rem;
    }
    return n1;
    
}
int calculateLCM(int n1,int n2,int gcd)
{
 int result=(n1*n2)/calculateGCD(n1,n2);
 return result;
}