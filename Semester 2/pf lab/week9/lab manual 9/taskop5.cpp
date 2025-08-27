#include <iostream>
using namespace std;
bool isEnter(int arr[],int size,int num)
{
   
   
    for(int i=0;i<size;i++)
    {
        if(num==arr[i+1])
        {
            return true;
        }
        else

        {
            return false;
        }
    }
    
}
main()
{

    int size,num;
     cout<<"Enter the size : ";
    cin>>size;
    int arr[size];   
    cout<<"Enter "<<size<<"numbers one per line : "<<endl;
    for(int i=0;i<size;i++)
    {
        cin>>arr[i];
        num=arr[i];
        if(isEnter(arr,size,num))
        {
            cout<<"Already Entered: "<<arr[i]<<endl;

        }
        
    }
    cout<<"Unique number enters : ";
    for(int i=0;i<size;i++)
    {
         if(isEnter(arr,size,num))
         {
            cout<<" ";
         }
         else
         {
            cout<<" "<<arr[i];
         }
    }


}

