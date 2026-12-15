const fs = require('fs');
const { init } = require('z3-solver');

function parseInput(input) {
    const lines = input.split('\n');
    
    return lines.map((line) => {
        const match = /\[(.+)\] (.+) \{(.+)\}/.exec(line);

        return {
            buttons: match[2].split(" ").map(
                (s) => s.slice(1, s.length - 1).split(",").map((x) => parseInt(x))
            ),
            joltage: match[3].split(",").map((x) => parseInt(x)),
        };
    });
}

async function solve(machines) {
    let totalPresses = 0;

    const { Context } = await init();

    const ctx = new Context("main");

    for (const machine of machines) {
        let presses = 0;

        const solver = new ctx.Optimize();

        const vars = machine.buttons.map((_, i) => 
            ctx.Int.const(String.fromCharCode(97 + i))
        );

        for (let i = 0; i < machine.joltage.length; i++) {
            let eq = null;

            for (let j = 0; j < machine.buttons.length; j++) {
                if (machine.buttons[j].includes(i)) {
                    if (eq === null) {
                        eq = vars[j];
                    } else {
                        eq = eq.add(vars[j]);
                    }
                }
            }

            eq = eq.eq(ctx.Int.val(machine.joltage[i]));

            solver.add(eq);
        }

        for (const v of vars)
            solver.add(v.ge(0));

        const sum = ctx.Sum(vars);
        
        solver.minimize(sum);

        // solver.add(
        //     x.add(y).eq(ctx.Int.val(10)),
        //     x.mul(2).sub(y).eq(ctx.Int.val(-1))
        // );

        const result = await solver.check();

        if (result === "sat") {
            const model = solver.model();

            for (const v of vars) {
                console.log(model.get(v).toString());
            }
        } else {
            throw new Error('solution is not found.');
        }

        break;

        totalPresses += presses;
    }

    return totalPresses;
}

async function main() {
    const input = fs.readFileSync('./input.sample.txt').toString();
    const machines = parseInput(input);

    const result = await solve(machines);

    console.log(result);
}

main();