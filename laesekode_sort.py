
liste = [5, 3, 1, 4]

n = len(liste)

for i in range(n - 1): # Vi behøver kun n-1 gennemløb
    for j in range(n - 1 - i):
        print(f"  Sammenligner {liste[j]} og {liste[j + 1]}")
        if liste[j] > liste[j + 1]:
            liste[j], liste[j + 1] = liste[j + 1], liste[j]
        print(f"  Liste nu: {liste}")
    print()

print("Sorteret liste:", liste)

