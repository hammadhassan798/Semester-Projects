#include <iostream>
using namespace std;
string nextcharacter(string word)
{
    for (int i = 0; i < 10; i++)
    {
        if (word[i] == 'z')
        {
            cout << "a";
        }
        else if (word[i] == 'Z')
        {
            cout << "A";
        }
        else if (word[i] == ' ')
        {
            cout << " ";
        }
        else
        {
            int asciiCode = word[i];
            asciiCode++;
            word[i] = asciiCode;
            cout << word[i];
        }
    }
}
main()
{
    string word;
    cout << "Enter the word";
    getline(cin, word);
    nextcharacter(word);
}