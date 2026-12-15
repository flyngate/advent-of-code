# Run:
#   uv run day10-part2.py
# 
# /// script
# requires-python = ">=3.12"
# dependencies = ["z3-solver"]
# ///

import re
from z3 import *

with open('./input.txt', 'r') as f:
    input = f.read()

machines = []

for line in input.split('\n'):
    match = re.search(r'\[.+\] (.+) \{(.+)\}', line)
    button_presses = match.group(1).split(' ')
    button_presses = list(map(lambda x: list(map(lambda y: int(y), x[1:-1].split(','))), button_presses))
    joltage = list(map(lambda x: int(x), match.group(2).split(',')))
    machines.append({
        'button_presses': button_presses,
        'joltage': joltage
    })

def solve_one(button_presses, joltage):
    vars = []
    opt = Optimize()

    for i in range(0, len(button_presses)):
        var = Int(chr(ord('a') + i))
        vars.append(var)
        opt.add(var >= 0)

    for i in range(0, len(joltage)):
        current_vars = []

        for j in range(0, len(button_presses)):
            if i in button_presses[j]:
                current_vars.append(vars[j])

        opt.add(Sum(current_vars) == joltage[i])

    opt.minimize(Sum(vars))

    if opt.check() == sat:
        model = opt.model()
        return sum([model[v].as_long() for v in vars])
    else:
        raise Exception('unsat', button_presses, joltage)

result = sum([solve_one(machine['button_presses'], machine['joltage']) for machine in machines])

print(result)
