
def part1(input):
    rotations = map(lambda line: int(line.replace("R", "+").replace("L", "-")), input.strip().split("\n"))
    dial = 50
    result = 0

    for rotation in rotations:
        dial = (dial + rotation) % 100

        if dial == 0:
            result += 1

    print(result)

def part2(input):
    rotations = map(lambda line: int(line.replace("R", "+").replace("L", "-")), input.strip().split("\n"))
    dial = 50
    result = 0
    direction = 1

    for rotation in rotations:
        rotation = rotation * direction

        if rotation < 0:
            dial = (100 - dial) % 100
            rotation = -rotation
            direction = -direction

        dial = dial + rotation
        result += dial // 100
        dial = dial % 100

    # for rotation in rotations:
    #     prev_dial = dial
    #     dial = dial + rotation

    #     if dial > 100:
    #         result += dial // 100

    #     if dial < 0:
    #         result += -(dial // 100) - 1 

    #         if prev_dial > 0:
    #             result += 1

    #     if dial == 0 or dial == 100:
    #         result += 1

    #     dial = dial % 100

    print(result)

with open('/Users/igor.stroganov/Downloads/input.sample.txt') as f:
    part2(f.read())

with open('/Users/igor.stroganov/Downloads/input.txt') as f:
    part2(f.read())
