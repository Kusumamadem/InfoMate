export interface ChatMessage {
    userMessage: string;
    botResponse: string;
    timestamp: Date;
    images?: string[];  // Array of image URLs
    imageDescriptions?: string[];  // Optional descriptions for each image
}