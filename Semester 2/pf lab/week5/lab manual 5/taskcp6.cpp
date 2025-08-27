#include<iostream>
using namespace std;
string checkalphabet(char x);     //prototype
main()
{
    char m;
    string result;
    cout<<"Enter a character(A/a) : ";
    cin>>m;
    result=checkalphabet(m);     ///calling  A FUNCITON
    cout<<result;
}
string checkalphabet(char x)
{
    if(x=='a')
    {
        cout<<"you have enter small: "<<x;
    }
    if(x=='A')
    {
        cout<<"You have enter capital :"<<x;
    }
}