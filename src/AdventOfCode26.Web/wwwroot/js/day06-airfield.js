export function centerOnLight(scrollContainer, light) {
    const containerBounds = scrollContainer.getBoundingClientRect();
    const lightBounds = light.getBoundingClientRect();
    const centerX = containerBounds.left + scrollContainer.clientLeft + scrollContainer.clientWidth / 2;
    const centerY = containerBounds.top + scrollContainer.clientTop + scrollContainer.clientHeight / 2;
    const lightX = lightBounds.left + lightBounds.width / 2;
    const lightY = lightBounds.top + lightBounds.height / 2;

    scrollContainer.scrollTo({
        left: scrollContainer.scrollLeft + lightX - centerX,
        top: scrollContainer.scrollTop + lightY - centerY,
        behavior: "smooth"
    });
}
