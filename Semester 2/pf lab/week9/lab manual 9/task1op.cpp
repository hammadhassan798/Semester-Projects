#include<iostream>
using namespace std;
int location();
main(){   
    location();

}
int location()
{
    int n;
    cout<<"Enter the length ";
    cin>>n;
    char word[n];
    cout<<"Enter a word : ";
    for (int i = 0; i < n; i++)
    {
        cin>>word[i];
    }
    
    for (int i=0;i<=n;i++)
    {
        cout<<word[i]<<"found at position "<<i<<endl;
    }
    
}