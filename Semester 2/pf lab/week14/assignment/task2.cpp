#include<iostream>
using namespace std;
int arr(int size,int num[]);
main()
{
    int siz;
    cout<<"Enter size : ";
    cin>>siz;
    cout<<"Enter elements : ";
    int array[siz];
    for(int i=0;i<siz;i++)
    {
        cin>>array[i];
    }
    int resu=arr(siz,array);
    cout<<resu;

}

int arr(int size,int num[])
{
    string res="";
    for(int i=0;i<5;i++)
    {
        res+=to_string(num[i]);
          if (i != size - 1) { 
            
          }
        
    }
        return  stoi(res);
}