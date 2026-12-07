const activeRuns = new Map();

export async function play(
    runId,
    track,
    movementCount,
    movementUnit,
    progress,
    positionLight,
    positionLabel,
    steps,
    waypoints,
    centerIndex,
    pitchPixels,
    commandsPerSecond) {
    const run = { stopped: false, finishTransition: null };
    const durationMs = 1000 / commandsPerSecond;
    const markers = Array.from(track.querySelectorAll(".robot-marker"));
    let currentWaypointIndex = 0;
    let completedCommands = 0;
    let totalMoves = 0;

    activeRuns.set(runId, run);

    const renderTrack = waypointIndex => {
        for (const marker of markers) {
            const offset = Number(marker.dataset.offset);
            const colorIndex = modulo(waypointIndex + offset - centerIndex, waypoints.length);
            const waypoint = waypoints[colorIndex];
            marker.querySelector(".waypoint-light").className = `waypoint-light ${waypoint.className}`;
            marker.querySelector(".waypoint-code").textContent = waypoint.code;
        }

        const waypoint = waypoints[waypointIndex];
        positionLight.className = `position-color-light ${waypoint.className}`;
        positionLabel.textContent = `${waypoint.name} (${waypoint.code})`;
    };

    const resetTrack = waypointIndex => {
        track.style.transition = "none";
        track.style.setProperty("--track-offset", "0px");
        renderTrack(waypointIndex);
        void track.offsetWidth;
        track.style.transition = `transform ${durationMs}ms linear`;
    };

    const waitForTransition = () => new Promise(resolve => {
        let finished = false;
        let timeoutId;
        const finish = () => {
            if (finished) {
                return;
            }

            finished = true;
            clearTimeout(timeoutId);
            track.removeEventListener("transitionend", onTransitionEnd);
            run.finishTransition = null;
            resolve();
        };
        const onTransitionEnd = event => {
            if (event.target === track && event.propertyName === "transform") {
                finish();
            }
        };

        run.finishTransition = finish;
        track.addEventListener("transitionend", onTransitionEnd);
        timeoutId = setTimeout(finish, durationMs + 2);
    });

    const updateMovementCount = moves => {
        movementCount.textContent = String(moves);
        movementUnit.textContent = moves === 1 ? "movimiento" : "movimientos";
    };

    try {
        resetTrack(currentWaypointIndex);

        for (let index = 0; index < steps.length; index++) {
            if (run.stopped) {
                break;
            }

            const step = steps[index];
            progress.textContent = `Comando ${index + 1} de ${steps.length}: ${step.instruction} avanza ${step.distance}`;

            const transition = waitForTransition();
            track.style.setProperty("--track-offset", `${step.distance * pitchPixels}px`);
            await transition;
            if (run.stopped) {
                break;
            }

            currentWaypointIndex = step.waypointIndex;
            completedCommands++;
            totalMoves = step.movesAfterInstruction;
            updateMovementCount(totalMoves);
            progress.textContent = `${completedCommands} de ${steps.length} comandos completados`;
            resetTrack(currentWaypointIndex);
        }

        if (run.stopped) {
            progress.textContent = `Ejecución detenida tras ${completedCommands} comandos`;
        } else {
            progress.textContent = `${completedCommands} comandos ejecutados`;
        }

        return {
            stopped: run.stopped,
            completedCommands,
            totalMoves,
            currentWaypointIndex
        };
    } finally {
        activeRuns.delete(runId);
        track.style.setProperty("--track-offset", "0px");
        track.style.removeProperty("transition");
    }
}

export function stop(runId) {
    const run = activeRuns.get(runId);
    if (!run) {
        return;
    }

    run.stopped = true;
    run.finishTransition?.();
}

function modulo(value, divisor) {
    return ((value % divisor) + divisor) % divisor;
}
