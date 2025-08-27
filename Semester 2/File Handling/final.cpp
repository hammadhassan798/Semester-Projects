#include <iostream>
#include<fstream>
using namespace std;
void loadData()
{
    string text;
    ifstream file("myfile1.txt");
    while (getline(file,text))
    {
        for(int i=0;text[i]!='#';i++)
        {
            string name=" ";
            name+=text[i];
        }
    }
    file.close();
    
}
main()
{
    loadData();
}