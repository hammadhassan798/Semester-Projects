#include<iostream>
using namespace std;
void generate(int length);
main()
{
    int lenght;
    int n1=0;
    cout<<"Enter the length of the Fibonocci series : ";
    cin>>lenght;
    cout<<n1<<",";
    generate(lenght);
}
void generate(int length)
{
    int n1=0,n2=1;
    cout<<n1<<",";
    cout<<n2<<",";
    int next;
   for(int i=1;i<=(length-2);i++)
   {
    next=n1+n2;
    cout<<next<<",";
    n1=n2;
    n2=next;
    
   }
}