import random

def setRandomList(n):
    values = []
    counts = [0 for _ in range(49)]
    for i in range(n):
        values.append([])
        while len(values[i]) < 6:
            x = 0
            while x == 0 or x in values[i]:
                x = random.randint(1, 49)
            values[i].append(x)
            counts[x - 1] += 1
    return values, counts

def printList(values):
    print("Zestawy wylosowanych liczb:")
    for i in range(len(values)):
        print(f"Losowanie {i + 1}: {" ".join(map(str, values[i]))}")


n = int(input("Ile zestawów wygenerować? "))

values, counts = setRandomList(n)
printList(values)

for i in range(49):
    print(f"Wystąpienia liczby {i}: {counts[i]}")